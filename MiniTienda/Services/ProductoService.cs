using MiniTienda.Adapters;
using MiniTienda.Model;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace MiniTienda.Services
{
    public class ProductoService
    {
        private ProductoAdapter productoAdapter;
        private DataSet ds;
        private const string NombreTabla = "producto";

        public ProductoService()
        {
            this.ds = new DataSet();
            this.productoAdapter = new ProductoAdapter();
        }

        private void AsegurarTablaCargada()
        {
            if (!this.ds.Tables.Contains(NombreTabla))
            {
                this.productoAdapter.GetAdapter().Fill(this.ds, NombreTabla);
            }
        }

        private static Producto MapearFila(DataRow dr)
        {
            return new Producto
            {
                id = Convert.ToInt32(dr["id"]),
                nombre = Convert.ToString(dr["nombre"]) ?? string.Empty,
                precio = dr["precio"] == DBNull.Value ? 0m : Convert.ToDecimal(dr["precio"]),
                stock = dr["stock"] == DBNull.Value ? 0 : Convert.ToInt32(dr["stock"]),
                CategoriaId = dr["categoria_id"] == DBNull.Value ? null : Convert.ToInt32(dr["categoria_id"])
            };
        }

        private static void EscribirFila(DataRow dr, Producto producto)
        {
            dr["nombre"] = producto.nombre.Trim();
            dr["precio"] = producto.precio;
            dr["stock"] = producto.stock;
            dr["categoria_id"] = (producto.CategoriaId.HasValue && producto.CategoriaId.Value > 0)
                ? producto.CategoriaId.Value
                : DBNull.Value;
        }

        private bool Validar(Producto producto, out string mensajeError)
        {
            mensajeError = string.Empty;

            if (string.IsNullOrWhiteSpace(producto.nombre))
            {
                mensajeError = "El nombre del producto es obligatorio.";
                return false;
            }

            if (producto.precio < 0)
            {
                mensajeError = "El precio no puede ser negativo.";
                return false;
            }

            if (producto.stock < 0)
            {
                mensajeError = "El stock no puede ser negativo.";
                return false;
            }

            return true;
        }

        public List<Producto> GetAll()
        {
            List<Producto> productos = new List<Producto>();

            if (this.ds != null)
            {
                if (this.ds.Tables.Contains(NombreTabla))
                {
                    this.ds.Tables[NombreTabla]!.Rows.Clear();
                }

                this.productoAdapter.GetAdapter().Fill(this.ds, NombreTabla);

                foreach (DataRow dr in this.ds.Tables[NombreTabla]!.Select())
                {
                    productos.Add(MapearFila(dr));
                }
            }

            return productos;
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

        public Producto? FindByID(int id)
        {
            DataRow? dr = FindDataRowByID(id);
            return dr == null ? null : MapearFila(dr);
        }

        public bool Save(Producto producto, out string mensajeError)
        {
            if (!Validar(producto, out mensajeError))
                return false;

            try
            {
                AsegurarTablaCargada();

                DataRow dr = this.ds.Tables[NombreTabla]!.NewRow();
                EscribirFila(dr, producto);
                this.ds.Tables[NombreTabla]!.Rows.Add(dr);

                this.productoAdapter.GetAdapter().Update(this.ds, NombreTabla);

                if (dr["id"] != DBNull.Value)
                {
                    producto.id = Convert.ToInt32(dr["id"]);
                }

                GetAll();
                return true;
            }
            catch (MySqlException ex)
            {
                this.ds.Tables[NombreTabla]?.RejectChanges();
                mensajeError = $"Error en la base de datos al guardar el producto: {ex.Message}";
                return false;
            }
        }

        public bool Update(Producto producto, out string mensajeError)
        {
            if (producto.id <= 0)
            {
                mensajeError = "Seleccioná un producto válido para modificar.";
                return false;
            }

            if (!Validar(producto, out mensajeError))
                return false;

            try
            {
                if (!exists(producto.id))
                {
                    mensajeError = "No se encontró el producto seleccionado.";
                    return false;
                }

                DataRow? row = FindDataRowByID(producto.id);
                if (row != null)
                {
                    EscribirFila(row, producto);
                    this.productoAdapter.GetAdapter().Update(this.ds, NombreTabla);
                    GetAll();
                }

                return true;
            }
            catch (MySqlException ex)
            {
                this.ds.Tables[NombreTabla]?.RejectChanges();
                mensajeError = $"Error en la base de datos al actualizar el producto: {ex.Message}";
                return false;
            }
        }

        public bool Delete(int id, out string mensajeError)
        {
            mensajeError = string.Empty;

            if (id <= 0)
            {
                mensajeError = "Seleccioná un producto para eliminar.";
                return false;
            }

            try
            {
                DataRow? row = FindDataRowByID(id);
                if (row == null)
                {
                    mensajeError = "No se encontró el producto a eliminar.";
                    return false;
                }

                row.Delete();
                this.productoAdapter.GetAdapter().Update(this.ds, NombreTabla);
                return true;
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                this.ds.RejectChanges();
                mensajeError = "No se puede eliminar el producto porque está asociado a una o más ventas.";
                return false;
            }
            catch (MySqlException ex)
            {
                this.ds.Tables[NombreTabla]?.RejectChanges();
                mensajeError = $"Error en la base de datos al eliminar el producto: {ex.Message}";
                return false;
            }
        }
    }
}