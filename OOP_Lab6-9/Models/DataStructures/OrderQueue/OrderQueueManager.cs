// Models/DataStructures/OrderQueue/OrderQueueManager.cs
using System;
using System.Collections.Generic;

namespace OOP_HM_Lab6_9.Models.DataStructures.OrderQueue;

public class OrderQueueManager
{
    private readonly Queue<RestaurantOrder> _queue = new();

    public void EnqueueOrder(RestaurantOrder order)
    {
        _queue.Enqueue(order);
        Console.WriteLine($"Додано замовлення: {order}");
    }

    public RestaurantOrder? DequeueOrder()
    {
        if (_queue.TryDequeue(out var order))
        {
            Console.WriteLine($"Виконано (видалено): {order}");
            return order;
        }
        Console.WriteLine("Черга порожня!");
        return null;
    }

    public RestaurantOrder? PeekOrder()
    {
        if (_queue.TryPeek(out var order))
        {
            Console.WriteLine($"Наступне замовлення: {order}");
            return order;
        }
        Console.WriteLine("Черга порожня!");
        return null;
    }

    public void DisplayNextOrder()
    {
        Console.WriteLine("\n=== НАСТУПНЕ ЗАМОВЛЕННЯ ===");
        PeekOrder();
    }
}