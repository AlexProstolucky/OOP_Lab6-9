using System;

namespace OOP_HM_Lab6_9.Models.ShopSystem.Products;

public abstract class Product : IProduct
{
    public string Name { get; }
    public decimal Price { get; }

    protected Product(string name, decimal price)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Назва товару не може бути порожньою.");
        if (price < 0)
            throw new ArgumentOutOfRangeException(nameof(price), "Ціна не може бути негативною.");

        Name = name;
        Price = price;
    }

    public abstract decimal CalculateDiscount();

    public decimal GetFinalPrice() => Price * (1 - CalculateDiscount() / 100);

    public override string ToString() => $"{Name} — {Price:C} → {GetFinalPrice():C} (знижка {CalculateDiscount()}%)";
}