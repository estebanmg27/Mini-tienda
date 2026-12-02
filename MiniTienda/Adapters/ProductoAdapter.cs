using MiniTienda.Db;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniTienda.Adapters
{
    public class ProductoAdapter
    {
        MySqlDataAdapter mySqlDataAdapter;
        MySqlCommand mySqlCommandInsert = null!;
        MySqlCommand mySqlCommandUpdate = null!;
        MySqlCommand mySqlCommandDelete = null!;
        MySqlCommand mySqlCommandSelect = null!;

        public ProductoAdapter()
        {
            this.mySqlDataAdapter = new MySqlDataAdapter();
            configCommand();
        }

        public MySqlDataAdapter GetAdapter()
        {
            return this.mySqlDataAdapter;
        }

        private void configCommand()
        {
            string querySelect = "select id, nombre, precio, stock, categoria_id from Producto;";
            string queryInsert = "insert into Producto(nombre, precio, stock, categoria_id) values(@nombre, @precio, @stock, @categoria_id);";
            string queryUpdate = "update Producto set nombre = @nombre, precio = @precio, stock = @stock, categoria_id = @categoria_id where id = @id;";
            string queryDelete = "delete from Producto where id = @id;";

            MySqlConnection conn = ConexionDB.Conexion();

            this.mySqlCommandSelect = new MySqlCommand(querySelect, conn);
            this.mySqlCommandInsert = new MySqlCommand(queryInsert, conn);
            this.mySqlCommandUpdate = new MySqlCommand(queryUpdate, conn);
            this.mySqlCommandDelete = new MySqlCommand(queryDelete, conn);

            this.mySqlDataAdapter.InsertCommand = this.mySqlCommandInsert;
            this.mySqlDataAdapter.UpdateCommand = this.mySqlCommandUpdate;
            this.mySqlDataAdapter.DeleteCommand = this.mySqlCommandDelete;
            this.mySqlDataAdapter.SelectCommand = this.mySqlCommandSelect;

            string strCommand = "select id from Producto where id = LAST_INSERT_ID();";
            this.mySqlDataAdapter.InsertCommand.CommandText += strCommand;

            MySqlParameter paramNombreIns = new MySqlParameter("@nombre", MySqlDbType.VarChar);
            paramNombreIns.SourceColumn = "nombre";
            paramNombreIns.Size = 100;

            MySqlParameter paramPrecioIns = new MySqlParameter("@precio", MySqlDbType.Decimal);
            paramPrecioIns.SourceColumn = "precio";

            MySqlParameter paramStockIns = new MySqlParameter("@stock", MySqlDbType.Int32);
            paramStockIns.SourceColumn = "stock";

            MySqlParameter paramCategoriaIns = new MySqlParameter("@categoria_id", MySqlDbType.Int32);
            paramCategoriaIns.SourceColumn = "categoria_id";

            this.mySqlCommandInsert.Parameters.Add(paramNombreIns);
            this.mySqlCommandInsert.Parameters.Add(paramPrecioIns);
            this.mySqlCommandInsert.Parameters.Add(paramStockIns);
            this.mySqlCommandInsert.Parameters.Add(paramCategoriaIns);

            MySqlParameter paramNombreUpd = new MySqlParameter("@nombre", MySqlDbType.VarChar);
            paramNombreUpd.SourceColumn = "nombre";
            paramNombreUpd.Size = 100;

            MySqlParameter paramPrecioUpd = new MySqlParameter("@precio", MySqlDbType.Decimal);
            paramPrecioUpd.SourceColumn = "precio";

            MySqlParameter paramStockUpd = new MySqlParameter("@stock", MySqlDbType.Int32);
            paramStockUpd.SourceColumn = "stock";

            MySqlParameter paramCategoriaUpd = new MySqlParameter("@categoria_id", MySqlDbType.Int32);
            paramCategoriaUpd.SourceColumn = "categoria_id";

            MySqlParameter paramIdUpd = new MySqlParameter("@id", MySqlDbType.Int32);
            paramIdUpd.SourceColumn = "id";

            this.mySqlCommandUpdate.Parameters.Add(paramNombreUpd);
            this.mySqlCommandUpdate.Parameters.Add(paramPrecioUpd);
            this.mySqlCommandUpdate.Parameters.Add(paramStockUpd);
            this.mySqlCommandUpdate.Parameters.Add(paramCategoriaUpd);
            this.mySqlCommandUpdate.Parameters.Add(paramIdUpd);

            MySqlParameter paramIdDel = new MySqlParameter("@id", MySqlDbType.Int32);
            paramIdDel.SourceColumn = "id";

            this.mySqlCommandDelete.Parameters.Add(paramIdDel);
        }
    }
}
