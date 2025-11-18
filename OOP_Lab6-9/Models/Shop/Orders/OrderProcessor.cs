// Models/ShopSystem/Orders/OrderProcessor.cs
using System;
using System.Threading;

namespace OOP_HM_Lab6_9.Models.ShopSystem.Orders;

public class OrderProcessor
{
    public void ProcessOrder(Order order)
    {
        Console.WriteLine($"\nОбробка замовлення #{order.OrderId}...");
        Thread.Sleep(1500);
        order.ChangeStatus(OrderStatus.Processing);

        Thread.Sleep(1000);
        order.ChangeStatus(OrderStatus.Shipped);

        Thread.Sleep(800);
        order.ChangeStatus(OrderStatus.Delivered);
    }
}