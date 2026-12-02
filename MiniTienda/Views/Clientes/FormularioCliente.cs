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
    public partial class FormularioCliente : UserControl
    {
        private ClienteService? clienteService;
        public FormularioCliente()
        {
            InitializeComponent();
        }

        public void SetService(ClienteService service)
        {
            this.clienteService = service;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (this.clienteService == null)
            {
                MessageBox.Show("El servicio de clientes no está inicializado.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

            if (!ValidarDatosCliente(email, telefono))
                return;

            Cliente nuevoCliente = new Cliente
            {
                Nombre = nombre,
                Email = email,
                Telefono = telefono
            };

            if (this.clienteService.Save(nuevoCliente, out string mensajeError))
            {
                MessageBox.Show("Cliente guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show(mensajeError, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            txtNombre.Clear();
            txtEmail.Clear();
            txtTelefono.Clear();
            txtNombre.Focus();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }
    }
}
