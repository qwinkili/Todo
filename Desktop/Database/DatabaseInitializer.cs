using Microsoft.Data.Sqlite;

namespace Desktop.Database
{
    public static class DatabaseInitializer
    {
        private const string ConnectionString = "Data Source=todo.db";

        public static string GetConnectionString()
        {
            return ConnectionString;
        }

        public static void Initialize()
        {
            using SqliteConnection connection = new SqliteConnection(ConnectionString);
            connection.Open();

            string sql = @"
                CREATE TABLE IF NOT EXISTS TokenStorage
                (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Token TEXT
                );
            ";

            using SqliteCommand command = new SqliteCommand(sql, connection);
            command.ExecuteNonQuery();
        }
    }
}