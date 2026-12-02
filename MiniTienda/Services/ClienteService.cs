using MiniTienda.Adapters;
using MiniTienda.Model;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace MiniTienda.Services
{
    public class ClienteService
    {
        private ClienteAdapter clienteAdapter;
        private DataSet ds;
        private const string NombreTabla = "cliente";

        public ClienteService()
        {
            this.clienteAdapter = new ClienteAdapter();
            this.ds = new DataSet();
        }

        private void AsegurarTablaCargada()
        {
            if (!this.ds.Tables.Contains(NombreTabla))
            {
                this.clienteAdapter.GetAdapter().Fill(this.ds, NombreTabla);
            }
        }

        public List<Cliente> GetAll()
        {
            List<Cliente> clientes = new List<Cliente>();

            if (this.ds != null)
            {
                if (this.ds.Tables.Contains(NombreTabla))
                {
                    this.ds.Tables[NombreTabla]!.Rows.Clear();
                }

                this.clienteAdapter.GetAdapter().Fill(this.ds, NombreTabla);

                foreach (DataRow dr in this.ds.Tables[NombreTabla]!.Select())
                {
                    Cliente cl = new Cliente
                    {
                        Id = Convert.ToInt32(dr["id"]),
                        Nombre = Convert.ToString(dr["nombre"]) ?? string.Empty,
                        Email = Convert.ToString(dr["email"]) ?? string.Empty,
                        Telefono = Convert.ToString(dr["telefono"])                    
                    };
                    clientes.Add(cl);
                }
            }

            return clientes;
        }

        public bool exists(int id)
        {
            AsegurarTablaCargada();
            DataRow? dataRow = this.ds.Tables[NombreTabla]!
                .Select()
                .FirstOrDefault(r => r.RowState != DataRowState.Deleted && Convert.ToInt32(r["id"]) == id);

            return dataRow != null;
        }

        public DataRow? FindDataRowByID(int id)
        {
            AsegurarTablaCargada();
            return this.ds.Tables[NombreTabla]!
                .Select()
                .FirstOrDefault(r => r.RowState != DataRowState.Deleted && Convert.ToInt32(r["id"]) == id);
        }

        public Cliente? FindByID(int id)
        {
            DataRow? dataRow = FindDataRowByID(id);
            if (dataRow == null)
            {
                return null;
            }

            return new Cliente
            {
                Id = Convert.ToInt32(dataRow["id"]),
                Nombre = Convert.ToString(dataRow["nombre"]) ?? string.Empty,
                Email = Convert.ToString(dataRow["email"]) ?? string.Empty,
                Telefono = Convert.ToString(dataRow["telefono"])
            };
        }

        public bool Save(Cliente cliente, out string mensajeError)
        {
            mensajeError = string.Empty;
            string nombreLimpio = cliente.Nombre.Trim();
            string emailLimpio = cliente.Email?.Trim() ?? string.Empty;
            string telefonoLimpio = cliente.Telefono?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(nombreLimpio))
            {
                mensajeError = "El nombre del cliente es obligatorio.";
                return false;
            }

            try
            {
                AsegurarTablaCargada();

                DataRow dr = this.ds.Tables[NombreTabla]!.NewRow();
                dr["nombre"] = nombreLimpio;
                dr["email"] = emailLimpio;
                dr["telefono"] = telefonoLimpio;
                this.ds.Tables[NombreTabla]!.Rows.Add(dr);

                this.clienteAdapter.GetAdapter().Update(this.ds, NombreTabla);

                GetAll();
                return true;
            }
            catch (MySqlException ex)
            {
                this.ds.Tables[NombreTabla]?.RejectChanges();
                mensajeError = $"Error en la base de datos al guardar el cliente: {ex.Message}";
                return false;
            }
        }

        public bool Update(Cliente cliente, out string mensajeError)
        {
            mensajeError = string.Empty;
            string nombreLimpio = cliente.Nombre.Trim();
            string emailLimpio = cliente.Email?.Trim() ?? string.Empty;
            string telefonoLimpio = cliente.Telefono?.Trim() ?? string.Empty;

            if (cliente.Id <= 0)
            {
                mensajeError = "Seleccioná un cliente válido para modificar.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(nombreLimpio))
            {
                mensajeError = "El nombre del cliente es obligatorio.";
                return false;
            }

            try
            {
                if (!exists(cliente.Id))
                {
                    mensajeError = "No se encontró el cliente seleccionado.";
                    return false;
                }

                DataRow? row = FindDataRowByID(cliente.Id);
                if (row != null)
                {
                    row["nombre"] = nombreLimpio;
                    row["email"] = emailLimpio;
                    row["telefono"] = telefonoLimpio;
                    this.clienteAdapter.GetAdapter().Update(this.ds, NombreTabla);
                }

                return true;
            }
            catch (MySqlException ex)
            {
                this.ds.Tables[NombreTabla]?.RejectChanges();
                mensajeError = $"Error en la base de datos al actualizar el cliente: {ex.Message}";
                return false;
            }
        }

        public bool Delete(int id, out string mensajeError)
        {
            mensajeError = string.Empty;

            if (id <= 0)
            {
                mensajeError = "Seleccioná un cliente para eliminar.";
                return false;
            }

            try
            {
                DataRow? row = FindDataRowByID(id);
                if (row == null)
                {
                    mensajeError = "No se encontró el cliente a eliminar.";
                    return false;
                }

                row.Delete();
                this.clienteAdapter.GetAdapter().Update(this.ds, NombreTabla);
                return true;
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                this.ds.Tables[NombreTabla]?.RejectChanges();
                mensajeError = "No se puede eliminar el cliente porque tiene ventas asociadas.";
                return false;
            }
            catch (MySqlException ex)
            {
                this.ds.Tables[NombreTabla]?.RejectChanges();
                mensajeError = $"Error en la base de datos al eliminar el cliente: {ex.Message}";
                return false;
            }
        }

    }
}
