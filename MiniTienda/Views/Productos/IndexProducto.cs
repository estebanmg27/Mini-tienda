using MiniTienda.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MiniTienda.Views.Productos
{
    public partial class IndexProducto : UserControl
    {
        private ProductoService productoService = null!;
        private CategoriaService categoriaService = null!;
        public IndexProducto()
        {
            InitializeComponent();
            this.categoriaService = new CategoriaService();
        }

        public void SetService(ProductoService prodService, CategoriaService catService)
        {
            this.productoService = prodService;
            if (catService != null)
            {
                this.categoriaService = catService;
            }
            onLoadViewLstProductos();
        }

        private void btnLista_Click(object sender, EventArgs e)
        {
            onLoadViewLstProductos();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            onLoadViewFormProducto();
        }

        private void onLoadViewLstProductos()
        {
            if (this.productoService == null) return;

            this.contenedor.Panel2.Controls.Clear();
            LstProductos lstProductos = new LstProductos();
            lstProductos.SetService(this.productoService, this.categoriaService);
            lstProductos.Dock = DockStyle.Fill;
            this.contenedor.Panel2.Controls.Add(lstProductos);
        }

        private void onLoadViewFormProducto()
        {
            if (this.productoService == null) return;

            this.contenedor.Panel2.Controls.Clear();
            FormularioProducto formProducto = new FormularioProducto();
            formProducto.SetServices(this.productoService, this.categoriaService);
            formProducto.Dock = DockStyle.Fill;
            this.contenedor.Panel2.Controls.Add(formProducto);
        }


    }
}
