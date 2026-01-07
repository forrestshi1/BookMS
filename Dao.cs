using MySql.Data.MySqlClient;
using System.Data;
using System.Data.SqlClient;

namespace BookMS
{
    class Dao
    {
        private string connStr =
            "Server=localhost;Database=bookdb;User=root;Password=123456;Charset=utf8;";

        private MySqlConnection GetConnection()
        {
            MySqlConnection conn = new MySqlConnection(connStr);
            conn.Open();
            return conn;
        }


        public MySqlCommand command(string sql)
        {
            MySqlCommand cmd = new MySqlCommand(sql,GetConnection());
            return cmd;
        }

        public int Execute(string sql)
        {
            return command(sql).ExecuteNonQuery();
        }

        public MySqlDataReader read(string sql)
        {
            return command(sql).ExecuteReader();
        }

        public void Close()
        {
            GetConnection().Close();
        }
    }
}
