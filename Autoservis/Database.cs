using System;
using System.IO;
using Microsoft.Data.Sqlite;

class Database
{
    public static string connectionString =
    "Data Source=autoservice.db;Foreign Keys=True";

    public static void Initialize()
    {
        using (var connection =
            new SqliteConnection(connectionString))
        {
            connection.Open();

            string path = Path.Combine(
                AppContext.BaseDirectory, "schema.sql");

            string sql = File.ReadAllText(path);

            SqliteCommand command =
                new SqliteCommand(sql, connection);

            command.ExecuteNonQuery();

            Console.WriteLine("База данных создана.");
        }
    }

    public static SqliteConnection GetConnection()
    {
        SqliteConnection connection =
            new SqliteConnection(connectionString);

        connection.Open();

        return connection;
    }
}
