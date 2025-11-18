using System;
using System.Collections.Generic;
using OOP_HM_Lab6_9.Models.ShopSystem.Products;

namespace OOP_HM_Lab6_9.Models.ShopSystem.Orders;

public delegate void OrderStatusChangedHandler(Order order, OrderStatus newStatus);

public class Order
{
    public int OrderId { get; }
    public List<IProduct> Items { get; } = new();
    public OrderStatus Status { get; private set; } = OrderStatus.Created;
    public event OrderStatusChangedHandler? OnStatusChanged;

    public Order(int orderId)
    {
        OrderId = orderId;
    }

    public void AddItem(IProduct product) => Items.Add(product);

    public decimal GetTotal() => Items.Sum(p => p.GetFinalPrice());

    public void ChangeStatus(OrderStatus newStatus)
    {
        Status = newStatus;
        OnStatusChanged?.Invoke(this, newStatus);
    }

    public override string ToString()
        => $"Замовлення #{OrderId} | Статус: {Status} | Товарів: {Items.Count} | Сума: {GetTotal():C}";
}