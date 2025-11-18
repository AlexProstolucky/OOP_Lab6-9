using System;

namespace OOP_HM_Lab6_9.Models.DataStructures.OrderQueue;

public static class OrderQueueDemo
{
    public static void Run()
    {
        Console.Clear();
        Console.WriteLine("=== ЗАВДАННЯ 4.2 — ЧЕРГА ЗАМОВЛЕНЬ У РЕСТОРАНІ ===\n");

        var queue = new OrderQueueManager();

        queue.EnqueueOrder(new RestaurantOrder(101, "Олег", "Борщ + котлета"));
        queue.EnqueueOrder(new RestaurantOrder(102, "Марія", "Салат Цезар"));
        queue.EnqueueOrder(new RestaurantOrder(103, "Іван", "Піца Маргарита"));

        queue.DisplayNextOrder();

        queue.DequeueOrder();
        queue.DisplayNextOrder();

        queue.EnqueueOrder(new RestaurantOrder(104, "Софія", "Стейк"));
        queue.DisplayNextOrder();
    }
}