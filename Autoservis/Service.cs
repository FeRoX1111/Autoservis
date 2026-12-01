using System;
using Microsoft.Data.Sqlite;

class Service
{
    public static void Add()
    {
        Console.Write("Название услуги: ");
        string name = Console.ReadLine();

        Console.Write("Описание: ");
        string description = Console.ReadLine();

        Console.Write("Стоимость: ");
        double price = double.Parse(Console.ReadLine());

        if (string.IsNullOrWhiteSpace(name) || price < 0)
        {
            Console.WriteLine("Некорректные данные.");
            return;
        }

        using (var connection = Database.GetConnection())
        {
            string sql = @"INSERT INTO Services
                (Name, Description, Price)
                VALUES (@name, @description, @price)";

            SqliteCommand command =
                new SqliteCommand(sql, connection);

            command.Parameters.AddWithValue("@name", name);
            command.Parameters.AddWithValue("@description", description);
            command.Parameters.AddWithValue("@price", price);

            command.ExecuteNonQuery();

            Console.WriteLine("Услуга добавлена.");
        }
    }
}
