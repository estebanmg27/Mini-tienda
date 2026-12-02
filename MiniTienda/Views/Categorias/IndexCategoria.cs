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
    public partial class IndexCategoria : UserControl
    {
        private CategoriaService categoriaService;
        public IndexCategoria()
        {
            this.categoriaService = new CategoriaService();
            InitializeComponent();
            this.onLoadViewListaCategoria();
        }

        private void btnLista_Click(object sender, EventArgs e)
        {
            this.onLoadViewListaCategoria();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            this.onLoadViewFormCategoria();
        }

        private void onLoadViewListaCategoria()
        {
            this.contenedor.Panel2.Controls.Clear();
            LstCategorias lstCategorias = new LstCategorias();
            lstCategorias.SetService(this.categoriaService);
            lstCategorias.Dock = DockStyle.Fill;
            this.contenedor.Panel2.Controls.Add(lstCategorias);
        }

        private void onLoadViewFormCategoria()
        {
            this.contenedor.Panel2.Controls.Clear();
            FormularioCategoria formCategorias = new FormularioCategoria();
            formCategorias.SetService(this.categoriaService);
            formCategorias.Dock = DockStyle.Fill;
            this.contenedor.Panel2.Controls.Add(formCategorias);
        }
    }
}
