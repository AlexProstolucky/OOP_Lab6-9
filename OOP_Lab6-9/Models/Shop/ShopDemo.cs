using System;
using OOP_HM_Lab6_9.Models.ShopSystem.Products;
using OOP_HM_Lab6_9.Models.ShopSystem.Orders;

namespace OOP_HM_Lab6_9.Models.ShopSystem;

public static class ShopDemo
{
    public static void Run()
    {
        Console.Clear();
        Console.WriteLine("=== ЗАВДАННЯ 3: СИСТЕМА МАГАЗИНУ ===\n");

        var catalog = new ProductCatalog();
        catalog.Add(new Book("Війна і мир", 899.99m, 1200));
        catalog.Add(new Electronics("iPhone 15", 54999m, 256));
        catalog.Add(new Clothing("Футболка Nike", 1299.99m, "L"));
        catalog.Add(new Book("Майстер і Маргарита", 349.99m, 480));

        catalog.DisplayAll();

        var order = new Order(1001);
        order.AddItem(catalog.Products[0]); 
        order.AddItem(catalog.Products[1]); 

        var notifier = new NotificationService();
        order.OnStatusChanged += notifier.SendNotification;

        Console.WriteLine($"\nСтворено: {order}");

        var processor = new OrderProcessor();
        processor.ProcessOrder(order);

        Console.WriteLine("\nЗамовлення завершено!");
    }
}