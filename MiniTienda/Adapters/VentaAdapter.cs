using MiniTienda.Db;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace MiniTienda.Adapters
{
     public class VentaAdapter
    {
        private readonly MySqlDataAdapter mySqlDataAdapter;
        private MySqlCommand mySqlCommandSelect = null!;
        private MySqlCommand mySqlCommandInsert = null!;
        private MySqlCommand mySqlCommandUpdate = null!;
        private MySqlCommand mySqlCommandDelete = null!;

        public VentaAdapter()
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
            string querySelect = "SELECT id, fecha, cliente_id, total FROM Venta;";
            string queryInsert = "INSERT INTO Venta (fecha, cliente_id, total) VALUES (@fecha, @cliente_id, @total);";
            string queryUpdate = "UPDATE Venta SET fecha = @fecha, cliente_id = @cliente_id, total = @total WHERE id = @id;";
            string queryDelete = "DELETE FROM Venta WHERE id = @id;";

            MySqlConnection conn = ConexionDB.Conexion();

            this.mySqlCommandSelect = new MySqlCommand(querySelect, conn);
            this.mySqlCommandInsert = new MySqlCommand(queryInsert, conn);
            this.mySqlCommandUpdate = new MySqlCommand(queryUpdate, conn);
            this.mySqlCommandDelete = new MySqlCommand(queryDelete, conn);

            this.mySqlDataAdapter.SelectCommand = this.mySqlCommandSelect;
            this.mySqlDataAdapter.InsertCommand = this.mySqlCommandInsert;
            this.mySqlDataAdapter.UpdateCommand = this.mySqlCommandUpdate;
            this.mySqlDataAdapter.DeleteCommand = this.mySqlCommandDelete;

            string strCommand = "select id from venta where id = LAST_INSERT_ID();";
            this.mySqlDataAdapter.InsertCommand.CommandText += strCommand;

            MySqlParameter InsFecha = new MySqlParameter("@fecha", MySqlDbType.Date);
            InsFecha.SourceColumn = "fecha";

            MySqlParameter InsClienteId = new MySqlParameter("@cliente_id", MySqlDbType.Int32);
            InsClienteId.SourceColumn = "cliente_id";

            MySqlParameter InsTotal = new MySqlParameter("@total", MySqlDbType.Decimal);
            InsTotal.SourceColumn = "total";

            this.mySqlCommandInsert.Parameters.Add(InsFecha);
            this.mySqlCommandInsert.Parameters.Add(InsClienteId);
            this.mySqlCommandInsert.Parameters.Add(InsTotal);
            this.mySqlCommandInsert.UpdatedRowSource = UpdateRowSource.FirstReturnedRecord;

            MySqlParameter UpdFecha = new MySqlParameter("@fecha", MySqlDbType.Date);
            UpdFecha.SourceColumn = "fecha";

            MySqlParameter UpdClienteId = new MySqlParameter("@cliente_id", MySqlDbType.Int32);
            UpdClienteId.SourceColumn = "cliente_id";

            MySqlParameter UpdTotal = new MySqlParameter("@total", MySqlDbType.Decimal);
            UpdTotal.SourceColumn = "total";

            MySqlParameter UpdId = new MySqlParameter("@id", MySqlDbType.Int32)
            {
                SourceColumn = "id",
                SourceVersion = DataRowVersion.Original
            };

            this.mySqlCommandUpdate.Parameters.Add(UpdFecha);
            this.mySqlCommandUpdate.Parameters.Add(UpdClienteId);
            this.mySqlCommandUpdate.Parameters.Add(UpdTotal);
            this.mySqlCommandUpdate.Parameters.Add(UpdId);

            MySqlParameter DelId = new MySqlParameter("@id", MySqlDbType.Int32)
            {
                SourceColumn = "id",
                SourceVersion = DataRowVersion.Original
            };
            this.mySqlCommandDelete.Parameters.Add(DelId);
        }
    }
}
