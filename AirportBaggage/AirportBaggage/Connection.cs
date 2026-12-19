using System.Configuration;
using MySql.Data.MySqlClient;

namespace AirportBaggage
{
    internal class DBUtils
    {
        public static MySqlConnection GetDBConnection()
        {
            string host = ConfigurationManager.AppSettings["DbHost"] ?? "127.0.0.1";
            int port = int.Parse(ConfigurationManager.AppSettings["DbPort"] ?? "3306");
            string database = ConfigurationManager.AppSettings["DbName"] ?? "mydb";
            string username = ConfigurationManager.AppSettings["DbUser"] ?? "root";
            string password = ConfigurationManager.AppSettings["DbPassword"] ?? "";

            return DBMySQLUtils.GetDBConnection(host, port, database, username, password);
        }
    }
}
