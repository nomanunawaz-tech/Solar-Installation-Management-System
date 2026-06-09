using MySqlConnector;

namespace FinalProject_G29.DAL
{
    public static class DatabaseHelper
    {
        public static string ConnectionString { get; set; } =
            "Server=localhost;Port=3306;Database=sims;User ID=root;Password=251207;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }
    }
}
