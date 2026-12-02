using MiniTienda.Model;
using MiniTienda.Services;  
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace MiniTienda.Views.Productos
{
    public partial class LstProductos : UserControl
    {
        private ProductoService productoService = null!;
        private CategoriaService categoriaService = null!;
        private int productoSeleccionadoId = 0;
        public LstProductos()
        {
            InitializeComponent();
        }

        public void SetService(ProductoService prodService, CategoriaService catService)
        {
            this.productoService = prodService;
            this.categoriaService = catService;
            CargarCategoriasCombo();
            RefrescarGrilla();
        }

        private void CargarCategoriasCombo()
        {
            if (this.categoriaService == null) return;

            cmbCategoria.DataSource = null;
            cmbCategoria.DisplayMember = "Nombre";
            cmbCategoria.ValueMember = "Id";
            cmbCategoria.DataSource = this.categoriaService.GetAll();
            cmbCategoria.SelectedIndex = -1;
        }

        private void RefrescarGrilla()
        {
            if (this.productoService == null) return;

            dgvProductos.DataSource = null;
            dgvProductos.DataSource = this.productoService.GetAll();
            productoSeleccionadoId = 0;
        }

        private void CargarSeleccionActual()
        {
            if (dgvProductos.CurrentRow == null) return;

            if (dgvProductos.CurrentRow.DataBoundItem is Producto seleccionado)
            {
                productoSeleccionadoId = seleccionado.id;
                txtNombre.Text = seleccionado.nombre;
                txtPrecio.Text = seleccionado.precio.ToString("0.00");
                txtStock.Text = seleccionado.stock.ToString();

                if (seleccionado.CategoriaId.HasValue)
                    cmbCategoria.SelectedValue = seleccionado.CategoriaId.Value;
                else
                    cmbCategoria.SelectedIndex = -1;
            }
        }

        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            CargarSeleccionActual();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (productoSeleccionadoId <= 0)
            {
                MessageBox.Show("Seleccioná un producto de la grilla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text.Trim(), NumberStyles.Any, CultureInfo.CurrentCulture, out decimal precio) &&
                !decimal.TryParse(txtPrecio.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out precio))
            {
                MessageBox.Show("Ingresá un precio válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtStock.Text.Trim(), out int stock))
            {
                MessageBox.Show("Ingresá un stock válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int? categoriaId = null;
            if (cmbCategoria.SelectedValue != null && int.TryParse(cmbCategoria.SelectedValue.ToString(), out int catId) && catId > 0)
            {
                categoriaId = catId;
            }

            Producto editado = new Producto
            {
                id = productoSeleccionadoId,
                nombre = txtNombre.Text.Trim(),
                precio = precio,
                stock = stock,
                CategoriaId = categoriaId
            };

            if (this.productoService.Update(editado, out string mensajeError))
            {
                MessageBox.Show("Producto actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefrescarGrilla();
                LimpiarEdicion();
            }
            else
            {
                MessageBox.Show(mensajeError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (productoSeleccionadoId <= 0)
            {
                MessageBox.Show("Seleccioná un producto de la grilla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("¿Seguro que querés eliminar este producto?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            if (this.productoService.Delete(productoSeleccionadoId, out string mensajeError))
            {
                MessageBox.Show("Producto eliminado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefrescarGrilla();
                LimpiarEdicion();
            }
            else
            {
                MessageBox.Show(mensajeError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarEdicion()
        {
            productoSeleccionadoId = 0;
            txtNombre.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
            cmbCategoria.SelectedIndex = -1;
        }
    }
}
