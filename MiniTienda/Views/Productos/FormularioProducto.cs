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
    public partial class FormularioProducto : UserControl
    {
        private ProductoService productoService = null!;
        private CategoriaService categoriaService = null!;

        public FormularioProducto()
        {
            InitializeComponent();
        }

        public void SetServices(ProductoService prodService, CategoriaService catService)
        {
            this.productoService = prodService;
            this.categoriaService = catService;
            CargarCategorias();
            LimpiarCampos();
        }

        private void CargarCategorias()
        {
            if (this.categoriaService == null) return;

            var categorias = this.categoriaService.GetAll();
            cmbCategoria.DataSource = null;
            cmbCategoria.DisplayMember = "Nombre";
            cmbCategoria.ValueMember = "Id";
            cmbCategoria.DataSource = categorias;
            cmbCategoria.SelectedIndex = -1;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (this.productoService == null)
            {
                MessageBox.Show("El servicio de productos no está inicializado.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nombre = txtNombre.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Ingresá el nombre del producto.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            string precioTexto = txtPrecio.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(precioTexto, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal precio) || precio < 0)
            {
                MessageBox.Show("Ingresá un precio válido mayor o igual a 0.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrecio.Focus();
                return;
            }

            if (!int.TryParse(txtStock.Text.Trim(), out int stock) || stock < 0)
            {
                MessageBox.Show("Ingresá un stock entero válido mayor o igual a 0.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStock.Focus();
                return;
            }

            if (cmbCategoria.SelectedIndex < 0 || cmbCategoria.SelectedValue == null ||
        !int.TryParse(cmbCategoria.SelectedValue.ToString(), out int categoriaId) || categoriaId <= 0)
            {
                MessageBox.Show("Seleccioná una categoría antes de guardar el producto.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategoria.Focus();
                return;
            }

            Producto nuevoProducto = new Producto
            {
                nombre = nombre,
                precio = precio,
                stock = stock,
                CategoriaId = categoriaId
            };

            if (this.productoService.Save(nuevoProducto, out string mensajeError))
            {
                MessageBox.Show("Producto guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show(mensajeError, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
            cmbCategoria.SelectedIndex = -1;
            txtNombre.Focus();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }
    }
}