using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniTienda.Db
{
    public class ConexionDB
    {
        public static MySqlConnection Conexion()
        {
            string server = "localhost";
            string port = "3306";
            string userId = "root";
            string password = "esteban";
            string db = "VentasDB";

            string strConn = string.Format("server = {0}; port = {1}; Uid = {2}; password = {3}; database = {4};", server, port, userId, password, db);
            MySqlConnection conn = new MySqlConnection(strConn);
            return conn;
        }
    }
}
