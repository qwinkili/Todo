using Desktop.Database;
using Microsoft.Data.Sqlite;

namespace Desktop.Services
{
    public static class TokenStorageService
    {
        public static void SaveToken(string token)
        {
            using SqliteConnection connection = new SqliteConnection(DatabaseInitializer.GetConnectionString());
            connection.Open();

            string deleteSql = "DELETE FROM TokenStorage;";
            using (SqliteCommand deleteCommand = new SqliteCommand(deleteSql, connection))
            {
                deleteCommand.ExecuteNonQuery();
            }

            string insertSql = "INSERT INTO TokenStorage (Token) VALUES (@token);";
            using SqliteCommand insertCommand = new SqliteCommand(insertSql, connection);
            insertCommand.Parameters.AddWithValue("@token", token ?? "");
            insertCommand.ExecuteNonQuery();
        }

        public static string GetToken()
        {
            using SqliteConnection connection = new SqliteConnection(DatabaseInitializer.GetConnectionString());
            connection.Open();

            string sql = "SELECT Token FROM TokenStorage LIMIT 1;";
            using SqliteCommand command = new SqliteCommand(sql, connection);

            object result = command.ExecuteScalar();

            if (result == null || result == System.DBNull.Value)
                return null;

            return result.ToString();
        }

        public static void ClearToken()
        {
            using SqliteConnection connection = new SqliteConnection(DatabaseInitializer.GetConnectionString());
            connection.Open();

            string sql = "DELETE FROM TokenStorage;";
            using SqliteCommand command = new SqliteCommand(sql, connection);
            command.ExecuteNonQuery();
        }
    }
}