using System;

namespace OOP_HM_Lab6_9.Models.ShopSystem.Orders;

public class NotificationService
{
    public void SendNotification(Order order, OrderStatus status)
    {
        Console.WriteLine($"[ПОВІДОМЛЕННЯ] Замовлення #{order.OrderId} змінено статус на: {status}");
        if (status == OrderStatus.Delivered)
            Console.WriteLine($"Дякуємо за покупку! Загальна сума: {order.GetTotal():C}");
    }
}