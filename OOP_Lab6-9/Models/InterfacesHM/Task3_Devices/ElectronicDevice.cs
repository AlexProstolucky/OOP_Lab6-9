using System;

namespace InterfacesHM.Models.Interfaces.Task3_Devices;

public abstract class ElectronicDevice : IProduct
{
    public string Name { get; init; }
    public string Manufacturer { get; init; }
    public decimal Price { get; init; }

    protected ElectronicDevice(string name, string manufacturer, decimal price)
        => (Name, Manufacturer, Price) = (name, manufacturer, price);

    public virtual void DisplayInfo()
        => Console.WriteLine($"{Name} | {Manufacturer} | Ціна: {Price:C}");
}