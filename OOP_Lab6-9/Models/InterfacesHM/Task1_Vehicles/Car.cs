using System;

namespace InterfacesHM.Models.Interfaces.Task1_Vehicles;

public class Car : IVehicle
{
    public string Brand { get; }
    public int Doors { get; }
    public bool IsRunning { get; private set; }

    public Car(string brand, int doors = 4) => (Brand, Doors) = (brand, doors);

    public void Start() => Console.WriteLine($"Автомобіль {Brand} запущено.");
    public void Stop() => Console.WriteLine($"Автомобіль {Brand} зупинено.");
    public void Drive() => Console.WriteLine($"Автомобіль {Brand} мчить по дорозі!");
    public string GetInfo() => $"Авто: {Brand}, {Doors} дверей";
}