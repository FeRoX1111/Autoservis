using System;

class Program
{
    static void Main()
    {
        Database.Initialize();

        while (true)
        {
            Console.WriteLine("\n АВТОСЕРВИС ");
            Console.WriteLine("1. Добавить клиента");
            Console.WriteLine("2. Добавить автомобиль");
            Console.WriteLine("3. Добавить услугу");
            Console.WriteLine("4. Создать заказ");
            Console.WriteLine("0. Выход");

            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Client.Add();
                    break;

                case "2":
                    Car.Add();
                    break;

                case "3":
                    Service.Add();
                    break;

                case "4":
                    Order.Add();
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Неверный пункт меню.");
                    break;
            }
        }
    }
}
