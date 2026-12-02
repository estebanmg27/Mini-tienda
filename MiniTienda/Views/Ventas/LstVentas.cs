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
    public partial class LstVentas : UserControl
    {
        private VentaService? ventaService;
        private ClienteService? clienteService;
        private ProductoService? productoService;
        private int ventaSeleccionadaId = 0;
        private int productoOriginalId = 0;
        private int cantidadOriginal = 0;

        public LstVentas()
        {
            InitializeComponent();
        }

        public void SetServices(VentaService ventaService, ClienteService clienteService, ProductoService productoService)
        {
            this.ventaService = ventaService;
            this.clienteService = clienteService;
            this.productoService = productoService;
            CargarClientes();
            CargarProductos();
            RefrescarGrilla();
            LimpiarCampos();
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

        private void RefrescarGrilla()
        {
            if (this.ventaService == null) return;

            dgvVentas.DataSource = null;
            dgvVentas.DataSource = this.ventaService.GetAll();
        }

        private void LimpiarCampos()
        {
            ventaSeleccionadaId = 0;
            productoOriginalId = 0;
            cantidadOriginal = 0;
            cmbCliente.SelectedIndex = -1;
            dtpFecha.Value = DateTime.Today;
            txtTotal.Clear();
            dgvVentas.ClearSelection();
        }

        private void CargarVentaSeleccionada()
        {
            if (dgvVentas.CurrentRow == null) return;

            Venta? seleccionada = dgvVentas.CurrentRow.DataBoundItem as Venta;

            if (seleccionada == null && dgvVentas.CurrentRow.Cells["Id"]?.Value != null &&
                int.TryParse(dgvVentas.CurrentRow.Cells["Id"].Value.ToString(), out int idFila) && idFila > 0)
            {
                seleccionada = this.ventaService?.FindByID(idFila);
            }

            if (seleccionada == null) return;

            ventaSeleccionadaId = seleccionada.Id;
            dtpFecha.Value = seleccionada.Fecha;

            if (seleccionada.ClienteId.HasValue && seleccionada.ClienteId.Value > 0)
                cmbCliente.SelectedValue = seleccionada.ClienteId.Value;
            else
                cmbCliente.SelectedIndex = -1;

            txtTotal.Text = seleccionada.Total.HasValue
                ? seleccionada.Total.Value.ToString("0.00", CultureInfo.InvariantCulture)
                : string.Empty;

            cmbProducto.SelectedIndex = -1;
            nudCantidad.Value = 0;
            productoOriginalId = 0;
            cantidadOriginal = 0;

            var productos = cmbProducto.DataSource as IEnumerable<Producto>
                ?? cmbProducto.Items.OfType<Producto>();

            var listaProductos = productos.Where(p => p != null && p.precio > 0).ToList();

            if (seleccionada.Total.HasValue && seleccionada.Total.Value > 0 && listaProductos.Count > 0)
            {
                decimal total = seleccionada.Total.Value;

                var exactos = listaProductos
                    .Where(p => total % p.precio == 0)
                    .OrderByDescending(p => p.precio)
                    .ToList();

                Producto? elegido = null;
                int cantidadElegida = 0;

                foreach (var p in exactos)
                {
                    int cant = (int)(total / p.precio);
                    if (cant >= 1 && cant >= nudCantidad.Minimum && cant <= nudCantidad.Maximum)
                    {
                        elegido = p;
                        cantidadElegida = cant;
                        break;
                    }
                }

                if (elegido == null)
                {
                    var aproximados = listaProductos
                        .Where(p => p.precio <= total + 0.01m)
                        .OrderByDescending(p => p.precio)
                        .ToList();

                    foreach (var p in aproximados)
                    {
                        int cant = (int)Math.Round(total / p.precio);
                        if (cant >= 1 && Math.Abs(p.precio * cant - total) <= 0.01m &&
                            cant >= nudCantidad.Minimum && cant <= nudCantidad.Maximum)
                        {
                            elegido = p;
                            cantidadElegida = cant;
                            break;
                        }
                    }
                }

                if (elegido != null)
                {
                    cmbProducto.SelectedValue = elegido.id;
                    nudCantidad.Value = cantidadElegida;
                    productoOriginalId = elegido.id;
                    cantidadOriginal = cantidadElegida;
                }
            }
        }

        private void dgvVentas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            CargarVentaSeleccionada();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (this.ventaService == null) return;

            if (ventaSeleccionadaId <= 0)
            {
                MessageBox.Show("Seleccioná una venta de la lista para eliminar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idProdDevolver = productoOriginalId > 0
                ? productoOriginalId
                : (cmbProducto.SelectedValue is int selId && selId > 0 ? selId : 0);

            int cantDevolver = cantidadOriginal > 0
                ? cantidadOriginal
                : (int)nudCantidad.Value;

            if (this.productoService != null && idProdDevolver > 0 && cantDevolver > 0)
            {
                Producto? prod = this.productoService.FindByID(idProdDevolver);
                if (prod != null)
                {
                    prod.stock += cantDevolver;
                    this.productoService.Update(prod, out _);
                }
            }

            if (this.ventaService.Delete(ventaSeleccionadaId, out string mensajeError))
            {
                MessageBox.Show("Venta eliminada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarProductos();
                RefrescarGrilla();
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show(mensajeError, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }





        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (this.ventaService == null || this.productoService == null) return;

            if (ventaSeleccionadaId <= 0)
            {
                MessageBox.Show("Seleccioná una venta de la lista para modificar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbProducto.SelectedItem is not Producto prodNuevo || prodNuevo.id <= 0)
            {
                MessageBox.Show("Seleccioná un producto.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int nuevaCantidad = (int)nudCantidad.Value;
            if (nuevaCantidad <= 0)
            {
                MessageBox.Show("La cantidad debe ser mayor a 0.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Producto? entidadProdNuevo = this.productoService.FindByID(prodNuevo.id);
            if (entidadProdNuevo == null)
            {
                MessageBox.Show("No se encontró el producto seleccionado.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int stockDisponible = entidadProdNuevo.stock;
            if (productoOriginalId == entidadProdNuevo.id && cantidadOriginal > 0)
            {
                stockDisponible += cantidadOriginal;
            }

            if (stockDisponible < nuevaCantidad)
            {
                MessageBox.Show($"Stock insuficiente. Disponible: {stockDisponible}.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal nuevoTotal = entidadProdNuevo.precio * nuevaCantidad;

            int? clienteId = null;
            if (cmbCliente.SelectedValue is int idCliente && idCliente > 0)
            {
                clienteId = idCliente;
            }

            Venta ventaEditada = new Venta
            {
                Id = ventaSeleccionadaId,
                Fecha = dtpFecha.Value.Date,
                ClienteId = clienteId,
                Total = nuevoTotal
            };

            if (!this.ventaService.Update(ventaEditada, out string mensajeError))
            {
                MessageBox.Show(mensajeError, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (productoOriginalId > 0 && cantidadOriginal > 0)
            {
                Producto? entidadProdOriginal = this.productoService.FindByID(productoOriginalId);
                if (entidadProdOriginal != null)
                {
                    entidadProdOriginal.stock += cantidadOriginal;
                    this.productoService.Update(entidadProdOriginal, out _);
                }
            }

            Producto? prodParaDescontar = this.productoService.FindByID(entidadProdNuevo.id);
            if (prodParaDescontar != null)
            {
                prodParaDescontar.stock -= nuevaCantidad;
                this.productoService.Update(prodParaDescontar, out _);
            }

            MessageBox.Show("Venta modificada y stock actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            CargarProductos();
            RefrescarGrilla();
            LimpiarCampos();
        }

        private void CalcularTotalEnTiempoReal()
        {
            Producto? prod = cmbProducto.SelectedItem as Producto;

            if (prod == null && cmbProducto.SelectedValue is int prodId && prodId > 0 && this.productoService != null)
            {
                prod = this.productoService.FindByID(prodId);
            }

            if (prod == null || prod.precio <= 0)
            {
                txtTotal.Text = "0.00";
                return;
            }

            int cantidad = (int)nudCantidad.Value;
            if (cantidad <= 0)
            {
                txtTotal.Text = "0.00";
                return;
            }

            decimal total = prod.precio * cantidad;
            txtTotal.Text = total.ToString("0.00", CultureInfo.InvariantCulture);
        }

        private void cmbProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalcularTotalEnTiempoReal();
        }

        private void nudCantidad_ValueChanged(object sender, EventArgs e)
        {
            CalcularTotalEnTiempoReal();
        }
    }
}
