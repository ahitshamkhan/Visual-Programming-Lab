using Npgsql;

namespace VP_lab_9_Database_Connection
{
    internal static class DbConfig
    {
        public static NpgsqlConnection GetConnection()
        {
            string connectionString =
                "Host=localhost;" +
                "Port=5432;" +
                "Database=StudentDB;" +
                "Username=postgres;" +
                "Password=geo khan g";

            return new NpgsqlConnection(connectionString);
        }
    }
}