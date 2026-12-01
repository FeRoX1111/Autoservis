using System;
using Microsoft.Data.Sqlite;

class Client
{
    public static void Add()
    {
        Console.Write("ФИО клиента: ");
        string name = Console.ReadLine();

        Console.Write("Телефон: ");
        string phone = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(phone))
        {
            Console.WriteLine("Заполните все поля.");
            return;
        }

        using (var connection = Database.GetConnection())
        {
            string sql = @"INSERT INTO Clients
                           (FullName, Phone)
                           VALUES (@name, @phone)";

            SqliteCommand command =
                new SqliteCommand(sql, connection);

            command.Parameters.AddWithValue("@name", name);
            command.Parameters.AddWithValue("@phone", phone);

            command.ExecuteNonQuery();

            Console.WriteLine("Клиент добавлен.");
        }
    }
}
