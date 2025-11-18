using System;

namespace InterfacesHM.Models.Interfaces.Task1_Vehicles;

public class Motorcycle : IVehicle
{
    public string Brand { get; }
    public bool IsRunning { get; private set; }

    public Motorcycle(string brand) => Brand = brand;

    public void Start() => Console.WriteLine($"Мотоцикл {Brand} — двигун ревить!");
    public void Stop() => Console.WriteLine($"Мотоцикл {Brand} зупинився.");
    public void Drive() => Console.WriteLine($"Мотоцикл {Brand} летить на повній!");
    public string GetInfo() => $"Мотоцикл: {Brand}";
}