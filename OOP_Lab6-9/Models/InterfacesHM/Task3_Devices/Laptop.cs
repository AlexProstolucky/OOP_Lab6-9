using System;

namespace InterfacesHM.Models.Interfaces.Task3_Devices;

public class Laptop : ElectronicDevice, IShoppable
{
    public string CPU { get; init; }
    public int RAM { get; init; }

    public Laptop(string name, string manufacturer, decimal price, string cpu, int ram)
        : base(name, manufacturer, price) => (CPU, RAM) = (cpu, ram);

    public override void DisplayInfo()
        => Console.WriteLine($"Ноутбук: {Name}, {CPU}, {RAM}GB RAM — {Price:C}");

    public void AddToCart() => Console.WriteLine($"Ноутбук {Name} додано в кошик!");
}