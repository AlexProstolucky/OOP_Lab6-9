using System;

namespace InterfacesHM.Models.Interfaces.Task1_Vehicles;

public static class VehicleDemo
{
    public static void Run()
    {
        Console.Clear();
        Console.WriteLine("=== ЗАВДАННЯ 1: АВТОПАРК (інтерфейс IVehicle) ===\n");

        IVehicle[] park =
        {
            new Car("Audi A6", 4),
            new Motorcycle("Suzuki GSX-R"),
            new Truck("Mercedes Actros", 40000)
        };

        foreach (var vehicle in park)
        {
            Console.WriteLine($"• {vehicle.GetInfo()}");
            vehicle.Start();
            vehicle.Drive();
            vehicle.Stop();
            Console.WriteLine();
        }
    }
}