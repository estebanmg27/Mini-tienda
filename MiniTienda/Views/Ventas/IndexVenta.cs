using MiniTienda.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MiniTienda.Views.Ventas
{
    public partial class IndexVenta : UserControl
    {
        private VentaService ventaService = null!;
        private ClienteService clienteService = null!;
        private ProductoService productoService = null!;
        public IndexVenta()
        {
            InitializeComponent();
        }

        public void SetServices(VentaService ventaService, ClienteService clienteService, ProductoService productoService)
        {
            this.ventaService = ventaService;
            this.clienteService = clienteService;
            this.productoService = productoService;
            MostrarLista();
        }

        private void CargarVistaEnPanel2(Control vista)
        {
            contenedor.Panel2.Controls.Clear();
            vista.Dock = DockStyle.Fill;
            contenedor.Panel2.Controls.Add(vista);
        }

        private void MostrarLista()
        {
            if (this.ventaService == null || this.clienteService == null) return;

            LstVentas lstVentas = new LstVentas();
            lstVentas.SetServices(this.ventaService, this.clienteService, this.productoService);
            CargarVistaEnPanel2(lstVentas);
        }

        private void MostrarFormulario()
        {
            if (this.ventaService == null || this.clienteService == null || this.productoService == null) return;

            FormularioVenta formularioVenta = new FormularioVenta();
            formularioVenta.SetServices(this.ventaService, this.clienteService, this.productoService);
            CargarVistaEnPanel2(formularioVenta);
        }

        private void btnLista_Click(object sender, EventArgs e)
        {
            MostrarLista();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            MostrarFormulario();
        }
    }
}
