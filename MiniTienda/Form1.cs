using MiniTienda.Model;
using MiniTienda.Services;
using MiniTienda.Views.Categorias;
using MiniTienda.Views.Clientes;
using MiniTienda.Views.Productos;
using MiniTienda.Views.Ventas;

namespace MiniTienda
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCategorias_Click(object sender, EventArgs e)
        {
            contenedor.Panel2.Controls.Clear();

            IndexCategoria indexCategoria = new IndexCategoria();
            indexCategoria.Dock = DockStyle.Fill;

            contenedor.Panel2.Controls.Add(indexCategoria);
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            contenedor.Panel2.Controls.Clear();

            IndexProducto indexProducto = new IndexProducto();
            indexProducto.SetService(new ProductoService(), new CategoriaService());
            indexProducto.Dock = DockStyle.Fill;

            contenedor.Panel2.Controls.Add(indexProducto);
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            contenedor.Panel2.Controls.Clear();

            IndexCliente indexCliente = new IndexCliente();
            indexCliente.Dock = DockStyle.Fill;

            contenedor.Panel2.Controls.Add(indexCliente);
        }

        private void btnVentas_Click(object sender, EventArgs e)
        {
            contenedor.Panel2.Controls.Clear();

            IndexVenta indexVenta = new IndexVenta();
            indexVenta.SetServices(new VentaService(), new ClienteService(), new ProductoService());
            indexVenta.Dock = DockStyle.Fill;

            contenedor.Panel2.Controls.Add(indexVenta);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}