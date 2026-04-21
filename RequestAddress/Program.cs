using System;
using RequestAddress;


const string CONNECTION_STRING = @"Data Source=C:\Users\college\RiderProjects\RequestAddress\address.db;";


var requestAddress = new RequestAddres(CONNECTION_STRING);

while (true)
{
    Console.Clear();
    Console.WriteLine("=== Меню работы с адресами ===");
    Console.WriteLine("1. Добавить адрес");
    Console.WriteLine("2. Обновить адрес по id");
    Console.WriteLine("3. Мягкое удаление адреса по id");
    Console.WriteLine("0. Выход");
    Console.Write("Выберите действие: ");

    string? choice = Console.ReadLine()?.Trim();

    if (choice == "1")
    {
        Console.Write("Город: ");
        string city = (Console.ReadLine() ?? "").Trim();

        Console.Write("Улица: ");
        string street = (Console.ReadLine() ?? "").Trim();

        Console.Write("Дом: ");
        string houseNumber = (Console.ReadLine() ?? "").Trim();

        if (string.IsNullOrEmpty(city))
        {
            Console.WriteLine("Город не может быть пустым.");
        }
        else if (string.IsNullOrEmpty(street))
        {
            Console.WriteLine("Улица не может быть пустой.");
        }
        else if (string.IsNullOrEmpty(houseNumber))
        {
            Console.WriteLine("Номер дома не может быть пустым.");
        }
        else if (requestAddress.AddAddress(city, street, houseNumber))
        {
            Console.WriteLine("Адрес успешно добавлен.");
        }
        else
        {
            Console.WriteLine("Ошибка при добавлении адреса (или неизвестная ошибка).");
        }

        Console.WriteLine("Нажмите Enter...");
        Console.ReadLine();
    }
    else if (choice == "2")
    {
        Console.Write("Введите id адреса: ");
        if (!int.TryParse(Console.ReadLine(), out int id) || id <= 0)
        {
            Console.WriteLine("Неверный id.");
            Console.WriteLine("Нажмите Enter...");
            Console.ReadLine();
            continue;
        }

        Console.Write("Новый город: ");
        string city = (Console.ReadLine() ?? "").Trim();

        Console.Write("Новая улица: ");
        string street = (Console.ReadLine() ?? "").Trim();

        Console.Write("Новый дом: ");
        string houseNumber = (Console.ReadLine() ?? "").Trim();

        Console.Write("Пометить как удалённый? (1/0, Enter = 0): ");
        bool isDeleted = Console.ReadLine()?.Trim() == "1";

        if (string.IsNullOrEmpty(city))
        {
            Console.WriteLine("Город не может быть пустым.");
        }
        else if (string.IsNullOrEmpty(street))
        {
            Console.WriteLine("Улица не может быть пустой.");
        }
        else if (string.IsNullOrEmpty(houseNumber))
        {
            Console.WriteLine("Номер дома не может быть пустым.");
        }
        else if (requestAddress.UpdateAddressById(id, city, street, houseNumber, isDeleted))
        {
            Console.WriteLine("Адрес успешно обновлён.");
        }
        else
        {
            Console.WriteLine("Адрес с таким id не найден или не изменён.");
        }

        Console.WriteLine("Нажмите Enter...");
        Console.ReadLine();
    }
    else if (choice == "3")
    {
        Console.Write("Введите id адреса для мягкого удаления: ");
        if (!int.TryParse(Console.ReadLine(), out int id) || id <= 0)
        {
            Console.WriteLine("Неверный id.");
            Console.WriteLine("Нажмите Enter...");
            Console.ReadLine();
            continue;
        }

        if (requestAddress.SoftDeleteAddressById(id))
        {
            Console.WriteLine("Адрес помечен как удалённый (Is_delete = 1).");
        }
        else
        {
            Console.WriteLine("Адрес с таким id не найден.");
        }

        Console.WriteLine("Нажмите Enter...");
        Console.ReadLine();
    }
    else if (choice == "0")
    {
        Console.WriteLine("Выход...");
        break;
    }
    else
    {
        Console.WriteLine("Неверный выбор. Нажмите Enter...");
        Console.ReadLine();
    }
}