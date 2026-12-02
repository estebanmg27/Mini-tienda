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
    public partial class FormularioCategoria : UserControl
    {
        private CategoriaService? categoriaService;
        public FormularioCategoria()
        {
            InitializeComponent();
        }

        public void SetService(CategoriaService service)
        {
            this.categoriaService = service;
        } 

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (this.categoriaService == null)
            {
                MessageBox.Show("No se inicializó el servicio de categorías.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var nuevaCategoria = new Categoria
            {
                Nombre = txtNombre.Text
            };

            if (this.categoriaService.Save(nuevaCategoria, out string mensajeError))
            {
                MessageBox.Show("Categoría guardada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtNombre.Clear();
                txtNombre.Focus();
            }
            else
            {
                MessageBox.Show(mensajeError, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
