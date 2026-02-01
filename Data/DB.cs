using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Rieltorskaya_kontora.Properties;

namespace Rieltorskaya_kontora
{
    class DB
    {
        MySqlConnection connection = new MySqlConnection("server="+ Settings.Default["server"].ToString()+"; port="+ Settings.Default["port"].ToString() + "; username="+ Settings.Default["user"].ToString() + "; password="+ Settings.Default["pass"].ToString() + "; database= rieltorskaya_kontora");

        public void openConnection()
        {
            if (connection.State == System.Data.ConnectionState.Closed)
                connection.Open();  
        }

        public void closeConnection()
        {
            if (connection.State == System.Data.ConnectionState.Open)
                connection.Close();
        }

        public MySqlConnection getConnection()
        {
            return connection;
        }
    }
}
