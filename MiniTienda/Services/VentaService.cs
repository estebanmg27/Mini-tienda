using MiniTienda.Adapters;
using MiniTienda.Model;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace MiniTienda.Services
{
    public class VentaService
    {
        private VentaAdapter ventaAdapter;
        private DataSet ds;
        private const string NombreTabla = "venta";

        public VentaService()
        {
            this.ds = new DataSet();
            this.ventaAdapter = new VentaAdapter();
        }

        private void AsegurarTablaCargada()
        {
            if (!this.ds.Tables.Contains(NombreTabla))
            {
                this.ventaAdapter.GetAdapter().Fill(this.ds, NombreTabla);
            }
        }

        public List<Venta> GetAll()
        {
            List<Venta> ventas = new List<Venta>();

            if (this.ds != null)
            {
                if (this.ds.Tables.Contains(NombreTabla))
                {
                    this.ds.Tables[NombreTabla]!.Rows.Clear();
                }

                this.ventaAdapter.GetAdapter().Fill(this.ds, NombreTabla);

                foreach (DataRow dr in this.ds.Tables[NombreTabla]!.Select())
                {
                    Venta v = new Venta
                    {
                        Id = Convert.ToInt32(dr["id"]),
                        Fecha = dr["fecha"] != DBNull.Value ? Convert.ToDateTime(dr["fecha"]) : DateTime.Today,
                        ClienteId = dr["cliente_id"] != DBNull.Value ? Convert.ToInt32(dr["cliente_id"]) : null,
                        Total = dr["total"] != DBNull.Value ? Convert.ToDecimal(dr["total"]) : null
                    };
                    ventas.Add(v);
                }
            }
            return ventas;
        }

        public bool Exists(int id)
        {
            AsegurarTablaCargada();
            DataRow? dataRow = this.ds.Tables[NombreTabla]!
                .Select()
                .FirstOrDefault(r => r.RowState != DataRowState.Deleted &&
                                     r["id"] != DBNull.Value &&
                                     Convert.ToInt32(r["id"]) == id);

            return dataRow != null;
        }

        public DataRow? FindDataRowByID(int id)
        {
            AsegurarTablaCargada();
            return this.ds.Tables[NombreTabla]!
                .Select()
                .FirstOrDefault(r => r.RowState != DataRowState.Deleted &&
                                     r["id"] != DBNull.Value &&
                                     Convert.ToInt32(r["id"]) == id);
        }

        public Venta? FindByID(int id)
        {
            DataRow? dr = FindDataRowByID(id);
            if (dr == null) return null;

            return new Venta
            {
                Id = Convert.ToInt32(dr["id"]),
                Fecha = dr["fecha"] != DBNull.Value ? Convert.ToDateTime(dr["fecha"]) : DateTime.Today,
                ClienteId = dr["cliente_id"] != DBNull.Value ? Convert.ToInt32(dr["cliente_id"]) : null,
                Total = dr["total"] != DBNull.Value ? Convert.ToDecimal(dr["total"]) : null
            };
        }

        public bool Save(Venta venta, out string mensajeError)
        {
            mensajeError = string.Empty;

            if (venta.Total.HasValue && venta.Total.Value < 0)
            {
                mensajeError = "El total de la venta no puede ser negativo.";
                return false;
            }

            try
            {
                AsegurarTablaCargada();

                DataRow dr = this.ds.Tables[NombreTabla]!.NewRow();
                dr["fecha"] = venta.Fecha.Date;
                dr["cliente_id"] = venta.ClienteId.HasValue && venta.ClienteId.Value > 0
                    ? venta.ClienteId.Value
                    : DBNull.Value;
                dr["total"] = venta.Total.HasValue ? venta.Total.Value : DBNull.Value;

                this.ds.Tables[NombreTabla]!.Rows.Add(dr);
                this.ventaAdapter.GetAdapter().Update(this.ds, NombreTabla);

                GetAll();
                return true;
            }
            catch (MySqlException ex)
            {
                this.ds.Tables[NombreTabla]?.RejectChanges();
                mensajeError = $"Error en la base de datos al guardar la venta: {ex.Message}";
                return false;
            }
        }

        public bool Update(Venta venta, out string mensajeError)
        {
            mensajeError = string.Empty;

            if (venta.Id <= 0)
            {
                mensajeError = "Seleccioná una venta válida para modificar.";
                return false;
            }

            if (venta.Total.HasValue && venta.Total.Value < 0)
            {
                mensajeError = "El total de la venta no puede ser negativo.";
                return false;
            }

            try
            {
                if (!Exists(venta.Id))
                {
                    mensajeError = "No se encontró la venta seleccionada.";
                    return false;
                }

                DataRow? row = FindDataRowByID(venta.Id);
                if (row != null)
                {
                    row["fecha"] = venta.Fecha.Date;
                    row["cliente_id"] = venta.ClienteId.HasValue && venta.ClienteId.Value > 0
                        ? venta.ClienteId.Value
                        : DBNull.Value;
                    row["total"] = venta.Total.HasValue ? venta.Total.Value : DBNull.Value;

                    this.ventaAdapter.GetAdapter().Update(this.ds, NombreTabla);
                }

                return true;
            }
            catch (MySqlException ex)
            {
                this.ds.Tables[NombreTabla]?.RejectChanges();
                mensajeError = $"Error en la base de datos al actualizar la venta: {ex.Message}";
                return false;
            }
        }

        public bool Delete(int id, out string mensajeError)
        {
            mensajeError = string.Empty;

            if (id <= 0)
            {
                mensajeError = "Seleccioná una venta para eliminar.";
                return false;
            }

            try
            {
                DataRow? row = FindDataRowByID(id);
                if (row == null)
                {
                    mensajeError = "No se encontró la venta a eliminar.";
                    return false;
                }

                row.Delete();
                this.ventaAdapter.GetAdapter().Update(this.ds, NombreTabla);
                return true;
            }
            catch (MySqlException ex)
            {
                this.ds.Tables[NombreTabla]?.RejectChanges();
                mensajeError = $"Error en la base de datos al eliminar la venta: {ex.Message}";
                return false;
            }
        }
    }
}
