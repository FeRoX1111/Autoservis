using System;
using Microsoft.Data.Sqlite;

class Car
{
    public static void Add()
    {
        Console.Write("ID клиента: ");
        int clientId = int.Parse(Console.ReadLine());

        Console.Write("Марка: ");
        string brand = Console.ReadLine();

        Console.Write("Модель: ");
        string model = Console.ReadLine();

        Console.Write("Год выпуска: ");
        int year = int.Parse(Console.ReadLine());

        Console.Write("Государственный номер: ");
        string number = Console.ReadLine();

        using (var connection = Database.GetConnection())
        {
            string sql = @"INSERT INTO Cars
                (ClientId, Brand, Model, Year, Number)
                VALUES
                (@clientId, @brand, @model, @year, @number)";

            SqliteCommand command =
                new SqliteCommand(sql, connection);

            command.Parameters.AddWithValue("@clientId", clientId);
            command.Parameters.AddWithValue("@brand", brand);
            command.Parameters.AddWithValue("@model", model);
            command.Parameters.AddWithValue("@year", year);
            command.Parameters.AddWithValue("@number", number);

            command.ExecuteNonQuery();

            Console.WriteLine("Автомобиль добавлен.");
        }
    }
}
