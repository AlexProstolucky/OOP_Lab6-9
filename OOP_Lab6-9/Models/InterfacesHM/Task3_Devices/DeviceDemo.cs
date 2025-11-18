using System;

namespace InterfacesHM.Models.Interfaces.Task3_Devices;

public static class DeviceDemo
{
    public static void Run()
    {
        Console.Clear();
        Console.WriteLine("=== ЗАВДАННЯ 3: ІНТЕРНЕТ-МАГАЗИН (IProduct + IShoppable + спадкування) ===\n");

        ElectronicDevice[] catalog =
        {
            new Smartphone("iPhone 15", "Apple", 54990m, 48),
            new Laptop("ThinkPad X1", "Lenovo", 78990m, "Intel i9", 32)
        };

        foreach (var item in catalog)
        {
            item.DisplayInfo();
            if (item is IShoppable s) s.AddToCart();
            Console.WriteLine();
        }
    }
}