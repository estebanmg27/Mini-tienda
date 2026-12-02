using MiniTienda.Adapters;
using MiniTienda.Model;
using MySqlConnector;
using System.Data;

namespace MiniTienda.Services
{
    public class CategoriaService
    {
        private CategoriaAdapter categoriaAdapter;
        private DataSet ds;
        private const string NombreTabla = "categoria";

        public CategoriaService()
        {
            this.categoriaAdapter = new CategoriaAdapter();
            this.ds = new DataSet();
        }

        private void AsegurarTablaCargada()
        {
            if (!this.ds.Tables.Contains(NombreTabla))
            {
                this.categoriaAdapter.GetAdapter().Fill(this.ds, NombreTabla);
            }
        }

        public List<Categoria> GetAll()
        {
            List<Categoria> categorias = new List<Categoria>();

            if (this.ds != null)
            {
                if (this.ds.Tables.Contains(NombreTabla))
                {
                    this.ds.Tables[NombreTabla]!.Rows.Clear();
                }

                this.categoriaAdapter.GetAdapter().Fill(this.ds, NombreTabla);

                foreach (DataRow dr in this.ds.Tables[NombreTabla]!.Select())
                {
                    Categoria c = new Categoria
                    {
                        Id = Convert.ToInt32(dr["id"]),
                        Nombre = Convert.ToString(dr["nombre"]) ?? string.Empty
                    };
                    categorias.Add(c);
                }
            }

            return categorias;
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

        public Categoria? FindByID(int id)
        {
            DataRow? dataRow = FindDataRowByID(id);
            if (dataRow == null)
            {
                return null;
            }

            return new Categoria
            {
                Id = Convert.ToInt32(dataRow["id"]),
                Nombre = Convert.ToString(dataRow["nombre"]) ?? string.Empty
            };
        }

        public bool Save(Categoria categoria, out string mensajeError)
        {
            mensajeError = string.Empty;
            string nombreLimpio = categoria.Nombre.Trim();

            if (string.IsNullOrWhiteSpace(nombreLimpio))
            {
                mensajeError = "El nombre de la categoría es obligatorio.";
                return false;
            }

            try
            {
                AsegurarTablaCargada();

                DataRow dr = this.ds.Tables[NombreTabla]!.NewRow();
                dr["nombre"] = nombreLimpio;
                this.ds.Tables[NombreTabla]!.Rows.Add(dr);

                this.categoriaAdapter.GetAdapter().Update(this.ds, NombreTabla);

                GetAll();
                return true;
            }
            catch (MySqlException ex)
            {
                this.ds.Tables[NombreTabla]?.RejectChanges();
                mensajeError = $"Error en la base de datos al guardar la categoría: {ex.Message}";
                return false;
            }
        }

        public bool Update(Categoria categoria, out string mensajeError)
        {
            mensajeError = string.Empty;
            string nombreLimpio = categoria.Nombre.Trim();

            if (categoria.Id <= 0)
            {
                mensajeError = "Seleccioná una categoría válida para modificar.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(nombreLimpio))
            {
                mensajeError = "El nombre de la categoría es obligatorio.";
                return false;
            }

            try
            {
                if (!exists(categoria.Id))
                {
                    mensajeError = "No se encontró la categoría seleccionada.";
                    return false;
                }

                DataRow? row = FindDataRowByID(categoria.Id);
                if (row != null)
                {
                    row["nombre"] = nombreLimpio;
                    this.categoriaAdapter.GetAdapter().Update(this.ds, NombreTabla);
                }

                return true;
            }
            catch (MySqlException ex)
            {
                this.ds.Tables[NombreTabla]?.RejectChanges();
                mensajeError = $"Error en la base de datos al actualizar la categoría: {ex.Message}";
                return false;
            }
        }

        public bool Delete(int id, out string mensajeError)
        {
            mensajeError = string.Empty;

            if (id <= 0)
            {
                mensajeError = "Seleccioná una categoría para eliminar.";
                return false;
            }

            try
            {
                DataRow? row = FindDataRowByID(id);
                if (row == null)
                {
                    mensajeError = "No se encontró la categoría a eliminar.";
                    return false;
                }

                row.Delete();
                this.categoriaAdapter.GetAdapter().Update(this.ds, NombreTabla);
                return true;
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                this.ds.Tables[NombreTabla]?.RejectChanges();
                mensajeError = "No se puede eliminar la categoría porque tiene productos asociados.";
                return false;
            }
            catch (MySqlException ex)
            {
                this.ds.Tables[NombreTabla]?.RejectChanges();
                mensajeError = $"Error en la base de datos al eliminar la categoría: {ex.Message}";
                return false;
            }
        }
    }
}