using MiniTienda.Model;
using MiniTienda.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MiniTienda.Views.Categorias
{
    public partial class LstCategorias : UserControl
    {
        private CategoriaService? categoriaService;
        private int categoriaSeleccionadaId = 0;

        public LstCategorias()
        {
            InitializeComponent();
            ConfigurarGrilla();
        }

        public void SetService(CategoriaService service)
        {
            this.categoriaService = service;
            CargarGrilla();
        }

        private void ConfigurarGrilla()
        {
            dgvCategorias.AutoGenerateColumns = true;
            dgvCategorias.ReadOnly = true;
            dgvCategorias.AllowUserToAddRows = false;
            dgvCategorias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategorias.MultiSelect = false;
            dgvCategorias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void CargarGrilla()
        {
            if (this.categoriaService == null) return;

            dgvCategorias.DataSource = null;
            dgvCategorias.DataSource = this.categoriaService.GetAll();
            categoriaSeleccionadaId = 0;
            txtNombreEditar.Clear();

            if (dgvCategorias.Columns["Id"] != null)
                dgvCategorias.Columns["Id"]!.HeaderText = "ID";

            if (dgvCategorias.Columns["Nombre"] != null)
                dgvCategorias.Columns["Nombre"]!.HeaderText = "Categoría";
        }

        private Categoria? ObtenerCategoriaSeleccionada()
        {
            return dgvCategorias.CurrentRow?.DataBoundItem as Categoria;
        }

        private void dgvCategorias_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var seleccionada = ObtenerCategoriaSeleccionada();
            if (seleccionada != null)
            {
                categoriaSeleccionadaId = seleccionada.Id;
                txtNombreEditar.Text = seleccionada.Nombre;
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (this.categoriaService == null) return;

            if (categoriaSeleccionadaId <= 0)
            {
                MessageBox.Show("Seleccioná una categoría de la tabla para modificar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var editada = new Categoria
            {
                Id = categoriaSeleccionadaId,
                Nombre = txtNombreEditar.Text
            };

            if (this.categoriaService.Update(editada, out string mensajeError))
            {
                MessageBox.Show("Categoría actualizada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarGrilla();
            }
            else
            {
                MessageBox.Show(mensajeError, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (this.categoriaService == null) return;

            var seleccionada = ObtenerCategoriaSeleccionada();
            if (seleccionada == null)
            {
                MessageBox.Show("Seleccioná una categoría de la tabla para eliminar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmacion = MessageBox.Show(
                $"¿Seguro que querés eliminar \"{seleccionada.Nombre}\"?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacion != DialogResult.Yes) return;

            if (this.categoriaService.Delete(seleccionada.Id, out string mensajeError))
            {
                MessageBox.Show("Categoría eliminada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarGrilla();
            }
            else
            {
                MessageBox.Show(mensajeError, "No se pudo eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
