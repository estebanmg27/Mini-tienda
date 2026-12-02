using MiniTienda.Model;
using MiniTienda.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Net.Mail;
using System.Text;
using System.Windows.Forms;

namespace MiniTienda.Views.Clientes
{
    public partial class LstClientes : UserControl
    {
        ClienteService? clienteService;
        private int clienteSeleccionadoId = 0;

        public LstClientes()
        {
            InitializeComponent();
            ConfigurarGrilla();
        }

        public void SetService(ClienteService service)
        {
            this.clienteService = service;
            CargarGrilla();
        }

        private void ConfigurarGrilla()
        {
            dgvClientes.AutoGenerateColumns = true;
            dgvClientes.ReadOnly = true;
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.MultiSelect = false;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void CargarGrilla()
        {
            if (this.clienteService == null) return;

            dgvClientes.DataSource = null;
            dgvClientes.DataSource = this.clienteService.GetAll();
            clienteSeleccionadoId = 0;
            txtNombre.Clear();

            if (dgvClientes.Columns["Id"] != null)
                dgvClientes.Columns["Id"]!.HeaderText = "ID";

            if (dgvClientes.Columns["Nombre"] != null)
                dgvClientes.Columns["Nombre"]!.HeaderText = "Nombre";

            if (dgvClientes.Columns["Email"] != null)
                dgvClientes.Columns["Email"]!.HeaderText = "Email";

            if (dgvClientes.Columns["Telefono"] != null)
                dgvClientes.Columns["Telefono"]!.HeaderText = "Teléfono";
        }

        private Cliente? ObtenerClienteSeleccionado()
        {
            return dgvClientes.CurrentRow?.DataBoundItem as Cliente;
        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var seleccionado = ObtenerClienteSeleccionado();
            if (seleccionado != null)
            {
                clienteSeleccionadoId = seleccionado.Id;
                txtNombre.Text = seleccionado.Nombre;
                txtEmail.Text = seleccionado.Email;
                txtTelefono.Text = seleccionado.Telefono;
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (this.clienteService == null)
            {
                MessageBox.Show("El servicio de clientes no está inicializado.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (clienteSeleccionadoId <= 0)
            {
                MessageBox.Show("Seleccioná un cliente de la grilla para modificar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nombre = txtNombre.Text.Trim();
            string email = txtEmail.Text.Trim();
            string telefono = txtTelefono.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Ingresá el nombre del cliente.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            if (!ValidarDatosCliente(email, telefono, clienteSeleccionadoId))
                return;

            Cliente clienteEditado = new Cliente
            {
                Id = clienteSeleccionadoId,
                Nombre = nombre,
                Email = email,
                Telefono = telefono
            };

            if (this.clienteService.Update(clienteEditado, out string mensajeError))
            {
                MessageBox.Show("Cliente actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarGrilla();
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show(mensajeError, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (this.clienteService == null) 
                return;

            var seleccionado = ObtenerClienteSeleccionado();
            if (seleccionado == null)
            {
                MessageBox.Show("Seleccioná un cliente de la tabla para eliminar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmacion = MessageBox.Show(
                $"¿Seguro que querés eliminar \"{seleccionado.Nombre}\"?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacion != DialogResult.Yes) return;

            if (this.clienteService.Delete(seleccionado.Id, out string mensajeError))
            {
                MessageBox.Show("Cliente eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarGrilla();
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show(mensajeError, "No se pudo eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private bool ValidarDatosCliente(string email, string telefono, int? clienteIdActual = null)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("El mail es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(telefono))
            {
                MessageBox.Show("El teléfono es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefono.Focus();
                return false;
            }

            if (!MailAddress.TryCreate(email, out MailAddress? mailAddr) ||
                mailAddr.Address != email ||
                !mailAddr.Host.Contains('.'))
            {
                MessageBox.Show("Ingresá un mail válido (ejemplo: nombre@dominio.com).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            bool mailRepetido = this.clienteService.GetAll().Any(c =>
                !string.IsNullOrWhiteSpace(c.Email) &&
                string.Equals(c.Email.Trim(), email, StringComparison.OrdinalIgnoreCase) &&
                (!clienteIdActual.HasValue || c.Id != clienteIdActual.Value));

            if (mailRepetido)
            {
                MessageBox.Show("Ya existe un cliente registrado con ese mail.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            return true;
        }

        private void LimpiarCampos()
        {
            clienteSeleccionadoId = 0;
            txtNombre.Clear();
            txtEmail.Clear();
            txtTelefono.Clear();
            dgvClientes.ClearSelection();
        }
    }
}
