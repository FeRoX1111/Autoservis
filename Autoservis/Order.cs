using System;
using Microsoft.Data.Sqlite;

class Order
{
    public static void Add()
    {
        Console.Write("ID автомобиля: ");
        int carId = int.Parse(Console.ReadLine());

        Console.Write("ID услуги: ");
        int serviceId = int.Parse(Console.ReadLine());

        Console.Write("Количество: ");
        int quantity = int.Parse(Console.ReadLine());

        if (quantity <= 0)
        {
            Console.WriteLine("Некорректное количество.");
            return;
        }

        using (var connection = Database.GetConnection())
        {
            string priceSql =
                "SELECT Price FROM Services WHERE Id = @id";

            SqliteCommand priceCommand =
                new SqliteCommand(priceSql, connection);

            priceCommand.Parameters.AddWithValue("@id", serviceId);

            object result = priceCommand.ExecuteScalar();

            if (result == null)
            {
                Console.WriteLine("Услуга не найдена.");
                return;
            }

            double price = Convert.ToDouble(result);

            string sql = "INSERT INTO Orders (CarId) VALUES (@carId)";

            SqliteCommand command =
                new SqliteCommand(sql, connection);

            command.Parameters.AddWithValue("@carId", carId);
            command.ExecuteNonQuery();

            SqliteCommand idCommand =
                new SqliteCommand(
                    "SELECT last_insert_rowid()", connection);

            long orderId =
                (long)idCommand.ExecuteScalar();

            string serviceSql = @"INSERT INTO OrderServices
                (OrderId, ServiceId, Quantity, Price)
                VALUES (@orderId, @serviceId, @quantity, @price)";

            SqliteCommand serviceCommand =
                new SqliteCommand(serviceSql, connection);

            serviceCommand.Parameters.AddWithValue("@orderId", orderId);
            serviceCommand.Parameters.AddWithValue("@serviceId", serviceId);
            serviceCommand.Parameters.AddWithValue("@quantity", quantity);
            serviceCommand.Parameters.AddWithValue("@price", price);

            serviceCommand.ExecuteNonQuery();

            Console.WriteLine("Заказ создан.");
            Console.WriteLine("Номер заказа: " + orderId);
            Console.WriteLine("Стоимость: " + price * quantity);
        }
    }
}
