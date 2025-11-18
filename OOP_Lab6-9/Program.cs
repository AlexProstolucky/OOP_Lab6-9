using OOP_HM_Lab6_9.Models.Collections.TaskManager;
using OOP_HM_Lab6_9.Models.Collections.UserManager;
using OOP_HM_Lab6_9.Models.ShopSystem;
using OOP_HM_Lab6_9.Models.DataStructures.DocumentStack;
using OOP_HM_Lab6_9.Models.DataStructures.OrderQueue;
using OOP_HM_Lab6_9.Models.DataStructures.BookStore;
using InterfacesHM.Models.Interfaces.Task1_Vehicles;
using InterfacesHM.Models.Interfaces.Task3_Devices;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.Title = "Лабораторна робота 6-9 | Повний набір завдань";

while (true)
{
    Console.Clear();
    Console.WriteLine("╔═══════════════════════════════════════════════════════╗");
    Console.WriteLine("║             ЛАБОРАТОРНА РОБОТА 6-9                    ║");
    Console.WriteLine("║                ООП — Повний комплект                  ║");
    Console.WriteLine("╠═══════════════════════════════════════════════════════╣");
    Console.WriteLine("║ 1 ─ Автопарк (інтерфейси)                             ║");
    Console.WriteLine("║ 2 ─ Керування завданнями (List)                       ║");
    Console.WriteLine("║ 3 ─ Керування користувачами (List)                    ║");
    Console.WriteLine("║ 4 ─ Інтернет-магазин (інтерфейси + спадкування)       ║");
    Console.WriteLine("║ 5 ─ Система магазину (знижки + замовлення + делегати) ║");
    Console.WriteLine("║ 6 ─ Стек документів (Stack<T>)                        ║");
    Console.WriteLine("║ 7 ─ Черга замовлень у ресторані (Queue<T>)            ║");
    Console.WriteLine("║ 8 ─ Магазин книг (Dictionary)                         ║");
    Console.WriteLine("║                                                       ║");
    Console.WriteLine("║ 0 ─ Вихід                                             ║");
    Console.WriteLine("╚═══════════════════════════════════════════════════════╝");

    Console.Write("\nОбери завдання (0–8): ");
    string? choice = Console.ReadLine()?.Trim(); 
    switch (choice)
    {
        case "1":
            VehicleDemo.Run();
            break;

        case "2":
            TaskDemo.Run();
            break;

        case "3":
            UserDemo.Run();
            break;

        case "4":
            DeviceDemo.Run();
            break;

        case "5":
            ShopDemo.Run();
            break;

        case "6":
            DocumentStackDemo.Run();
            break;

        case "7":
            OrderQueueDemo.Run();
            break;

        case "8":
            BookStoreDemo.Run();
            break;

        case "0":
            Console.WriteLine("\nДо зустрічі! Успіхів на захисті");
            return;

        default:
            Console.WriteLine("\nНевірний вибір! Спробуй ще раз.");
            break;
    }

    
    
    
    Console.WriteLine("\n\nНатисни будь-яку клавішу, щоб повернутися в меню...");
    Console.ReadKey();
}