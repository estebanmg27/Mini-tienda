using MiniTienda.Db;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniTienda.Adapters
{
    public class CategoriaAdapter
    {
        MySqlDataAdapter mySqlDataAdapter;
        MySqlCommand mySqlCommandInsert = null!;
        MySqlCommand mySqlCommandUpdate = null!;
        MySqlCommand mySqlCommandDelete = null!;
        MySqlCommand mySqlCommandSelect = null!;

        public CategoriaAdapter()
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
            string querySelect = "select * from categoria;";
            string queryInsert = "insert into categoria(nombre) values(@nombre);";
            string queryUpdate = "update categoria set nombre = @nombre where id = @id;";
            string queryDelete = "delete from categoria where id = @id;";

            MySqlConnection conn = ConexionDB.Conexion();

            this.mySqlCommandSelect = new MySqlCommand(querySelect, conn);
            this.mySqlCommandInsert = new MySqlCommand(queryInsert, conn);
            this.mySqlCommandUpdate = new MySqlCommand(queryUpdate, conn);
            this.mySqlCommandDelete = new MySqlCommand(queryDelete, conn);

            this.mySqlDataAdapter.InsertCommand = this.mySqlCommandInsert;
            this.mySqlDataAdapter.UpdateCommand = this.mySqlCommandUpdate;
            this.mySqlDataAdapter.DeleteCommand = this.mySqlCommandDelete;
            this.mySqlDataAdapter.SelectCommand = this.mySqlCommandSelect;

            string strCommand = "select id from categoria where id = LAST_INSERT_ID();";
            this.mySqlDataAdapter.InsertCommand.CommandText += strCommand;

            MySqlParameter paramName = new MySqlParameter("@nombre", MySqlDbType.VarChar);
            paramName.SourceColumn = "nombre";
            paramName.Size = 255;

            MySqlParameter paramId = new MySqlParameter("@id", MySqlDbType.Int32);
            paramId.SourceColumn = "id";

            this.mySqlCommandInsert.Parameters.Add(paramName);

            this.mySqlCommandUpdate.Parameters.Add(paramName);
            this.mySqlCommandUpdate.Parameters.Add(paramId);

            this.mySqlCommandDelete.Parameters.Add(paramId);

            this.mySqlCommandInsert.UpdatedRowSource = System.Data.UpdateRowSource.FirstReturnedRecord;
        }
    }
}
