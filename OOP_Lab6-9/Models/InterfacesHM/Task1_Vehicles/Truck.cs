using System;

namespace InterfacesHM.Models.Interfaces.Task1_Vehicles;

public class Truck : IVehicle
{
    public string Brand { get; }
    public int MaxLoadKg { get; }
    public bool IsRunning { get; private set; }

    public Truck(string brand, int maxLoadKg = 30000) => (Brand, MaxLoadKg) = (brand, maxLoadKg);

    public void Start() => Console.WriteLine($"Вантажівка {Brand} заводиться з гуркотом...");
    public void Stop() => Console.WriteLine($"Вантажівка {Brand} зупинилася.");
    public void Drive() => Console.WriteLine($"Вантажівка {Brand} везе {MaxLoadKg} кг вантажу.");
    public string GetInfo() => $"Вантажівка: {Brand}, вантажопідйомність: {MaxLoadKg} кг";
}