using System;

namespace InterfacesHM.Models.Interfaces.Task3_Devices;

public class Smartphone : ElectronicDevice, IShoppable
{
    public int CameraMP { get; init; }

    public Smartphone(string name, string manufacturer, decimal price, int camera)
        : base(name, manufacturer, price) => CameraMP = camera;

    public override void DisplayInfo()
        => Console.WriteLine($"Смартфон: {Name} ({Manufacturer}), Камера: {CameraMP}МП — {Price:C}");

    public void AddToCart() => Console.WriteLine($"Смартфон {Name} додано в кошик!");
}