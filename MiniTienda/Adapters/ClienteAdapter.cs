using MiniTienda.Db;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniTienda.Adapters
{
    public class ClienteAdapter
    {
        MySqlDataAdapter mySqlDataAdapter;
        MySqlCommand mySqlCommandInsert = null!;
        MySqlCommand mySqlCommandUpdate = null!;
        MySqlCommand mySqlCommandDelete = null!;
        MySqlCommand mySqlCommandSelect = null!;

        public ClienteAdapter()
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
            string querySelect = "select * from cliente;";
            string queryInsert = "insert into cliente(nombre, email, telefono) values(@nombre, @email, @telefono);";
            string queryUpdate = "update cliente set nombre = @nombre, email = @email, telefono = @telefono where id = @id;";
            string queryDelete = "delete from cliente where id = @id;";

            MySqlConnection conn = ConexionDB.Conexion();

            this.mySqlCommandSelect = new MySqlCommand(querySelect, conn);
            this.mySqlCommandInsert = new MySqlCommand(queryInsert, conn);
            this.mySqlCommandUpdate = new MySqlCommand(queryUpdate, conn);
            this.mySqlCommandDelete = new MySqlCommand(queryDelete, conn);

            this.mySqlDataAdapter.InsertCommand = this.mySqlCommandInsert;
            this.mySqlDataAdapter.UpdateCommand = this.mySqlCommandUpdate;
            this.mySqlDataAdapter.DeleteCommand = this.mySqlCommandDelete;
            this.mySqlDataAdapter.SelectCommand = this.mySqlCommandSelect;

            string strCommand = "select id from cliente where id = LAST_INSERT_ID();";
            this.mySqlDataAdapter.InsertCommand.CommandText += strCommand;

            MySqlParameter paramInsertNombre = new MySqlParameter("@nombre", MySqlDbType.VarChar, 100);
            paramInsertNombre.SourceColumn = "nombre";

            MySqlParameter paramInsertEmail = new MySqlParameter("@email", MySqlDbType.VarChar, 100);
            paramInsertEmail.SourceColumn = "email";

            MySqlParameter paramInsertTelefono = new MySqlParameter("@telefono", MySqlDbType.VarChar, 100);
            paramInsertTelefono.SourceColumn = "telefono";

            this.mySqlCommandInsert.Parameters.Add(paramInsertNombre);
            this.mySqlCommandInsert.Parameters.Add(paramInsertEmail);
            this.mySqlCommandInsert.Parameters.Add(paramInsertTelefono);

            MySqlParameter paramUpdateNombre = new MySqlParameter("@nombre", MySqlDbType.VarChar, 100);
            paramUpdateNombre.SourceColumn = "nombre";

            MySqlParameter paramUpdateEmail = new MySqlParameter("@email", MySqlDbType.VarChar, 100);
            paramUpdateEmail.SourceColumn = "email";

            MySqlParameter paramUpdateTelefono = new MySqlParameter("@telefono", MySqlDbType.VarChar, 100);
            paramUpdateTelefono.SourceColumn = "telefono";

            MySqlParameter paramUpdateId = new MySqlParameter("@id", MySqlDbType.Int32);
            paramUpdateId.SourceColumn = "id";
            paramUpdateId.SourceVersion = System.Data.DataRowVersion.Original;

            this.mySqlCommandUpdate.Parameters.Add(paramUpdateNombre);
            this.mySqlCommandUpdate.Parameters.Add(paramUpdateEmail);
            this.mySqlCommandUpdate.Parameters.Add(paramUpdateTelefono);
            this.mySqlCommandUpdate.Parameters.Add(paramUpdateId);

            MySqlParameter paramDeleteId = new MySqlParameter("@id", MySqlDbType.Int32);
            paramDeleteId.SourceColumn = "id";
            paramDeleteId.SourceVersion = System.Data.DataRowVersion.Original;

            this.mySqlCommandDelete.Parameters.Add(paramDeleteId);
        }

    }
}
