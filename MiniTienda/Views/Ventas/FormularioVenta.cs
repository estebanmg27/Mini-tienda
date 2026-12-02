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

namespace MiniTienda.Views.Ventas
{
    public partial class FormularioVenta : UserControl
    {
        private VentaService? ventaService;
        private ClienteService? clienteService;
        private ProductoService? productoService;
        public FormularioVenta()
        {
            InitializeComponent();
        }

        public void SetServices(VentaService ventaService, ClienteService clienteService, ProductoService productoService)
        {
            this.ventaService = ventaService;
            this.clienteService = clienteService;
            this.productoService = productoService;
            ConectarEventosCalculo();
            CargarClientes();
            CargarProductos();
            LimpiarCampos();
        }

        private void CargarProductos()
        {
            if (this.productoService == null) return;

            List<Producto> productos = this.productoService.GetAll();

            cmbProducto.DataSource = null;
            cmbProducto.DisplayMember = "nombre";
            cmbProducto.ValueMember = "id";
            cmbProducto.DataSource = productos;
            cmbProducto.SelectedIndex = -1;
        }

        private void CargarClientes()
        {
            if (this.clienteService == null) return;

            var clientes = this.clienteService.GetAll()
        .OrderBy(c => c.Nombre)
        .ToList();

            cmbCliente.DataSource = null;
            cmbCliente.DisplayMember = "Nombre";
            cmbCliente.ValueMember = "Id";
            cmbCliente.DataSource = clientes;
            cmbCliente.SelectedIndex = -1;
        }

        private void LimpiarCampos()
        {
            dtpFecha.Value = DateTime.Today;
            cmbCliente.SelectedIndex = -1;
            txtTotal.Clear();
        }

        private bool eventosConectados = false;

        private void ConectarEventosCalculo()
        {
            if (eventosConectados) return;

            cmbProducto.SelectedIndexChanged += cmbProducto_SelectedIndexChanged;
            nudCantidad.ValueChanged += nudCantidad_ValueChanged;
            eventosConectados = true;
        }

        private void cmbProducto_SelectedIndexChanged(object? sender, EventArgs e)
        {
            CalcularTotal();
        }

        private void nudCantidad_ValueChanged(object? sender, EventArgs e)
        {
            CalcularTotal();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (this.ventaService == null || this.productoService == null) return;

            if (cmbProducto.SelectedItem is not Producto productoSeleccionado)
            {
                MessageBox.Show("Seleccioná un producto.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int cantidad = (int)nudCantidad.Value;
            if (cantidad <= 0)
            {
                MessageBox.Show("La cantidad debe ser mayor a 0.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Producto? productoActual = this.productoService.FindByID(productoSeleccionado.id);
            if (productoActual == null)
            {
                MessageBox.Show("No se encontró el producto seleccionado.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (productoActual.stock < cantidad)
            {
                MessageBox.Show($"Stock insuficiente. Disponible: {productoActual.stock}.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal totalCalculado = productoActual.precio * cantidad;

            if (cmbCliente.SelectedIndex < 0 || cmbCliente.SelectedValue == null ||
                !int.TryParse(cmbCliente.SelectedValue.ToString(), out int clienteId) || clienteId <= 0)
            {
                MessageBox.Show("Seleccioná un cliente antes de registrar la venta.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCliente.Focus();
                return;
            }

            Venta nuevaVenta = new Venta
            {
                Fecha = dtpFecha.Value.Date,
                ClienteId = clienteId,
                Total = totalCalculado
            };

            if (!this.ventaService.Save(nuevaVenta, out string mensajeError))
            {
                MessageBox.Show(mensajeError, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            productoActual.stock -= cantidad;
            if (!this.productoService.Update(productoActual, out string errorProducto))
            {
                MessageBox.Show($"La venta se guardó, pero hubo un error al actualizar el stock: {errorProducto}", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Venta registrada y stock actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            CargarProductos();
            LimpiarCampos();
        }

        private void CalcularTotal()
        {
            if (cmbProducto.SelectedItem is not Producto productoSeleccionado)
            {
                txtTotal.Clear();
                return;
            }

            int cantidad = (int)nudCantidad.Value;
            if (cantidad <= 0)
            {
                txtTotal.Clear();
                return;
            }

            decimal total = productoSeleccionado.precio * cantidad;
            txtTotal.Text = total.ToString("0.00");
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }
    }
}
