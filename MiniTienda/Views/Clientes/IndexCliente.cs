using MiniTienda.Services;
using MiniTienda.Views.Categorias;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MiniTienda.Views.Clientes
{
    public partial class IndexCliente : UserControl
    {
        private ClienteService clienteService;
        public IndexCliente()
        {
            this.clienteService = new ClienteService();
            InitializeComponent();
            this.onLoadViewListaCliente();
        }

        private void btnLista_Click(object sender, EventArgs e)
        {
            this.onLoadViewListaCliente();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            this.onLoadViewFormClientes();
        }

        private void onLoadViewListaCliente()
        {
            this.contenedor.Panel2.Controls.Clear();
            LstClientes lstClientes = new LstClientes();
            lstClientes.SetService(this.clienteService);
            lstClientes.Dock = DockStyle.Fill;
            this.contenedor.Panel2.Controls.Add(lstClientes);
        }

        private void onLoadViewFormClientes()
        {
            this.contenedor.Panel2.Controls.Clear();
            FormularioCliente formClientes = new FormularioCliente();
            formClientes.SetService(this.clienteService);
            formClientes.Dock = DockStyle.Fill;
            this.contenedor.Panel2.Controls.Add(formClientes);
        }
    }
}
