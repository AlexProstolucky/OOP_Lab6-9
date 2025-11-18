namespace OOP_HM_Lab6_9.Models.ShopSystem.Products;

public class Clothing : Product
{
    public string Size { get; }

    public Clothing(string name, decimal price, string size) : base(name, price)
        => Size = size;

    public override decimal CalculateDiscount() => 25; // завжди 25%

    public override string ToString() => $"Одяг: {base.ToString()}, розмір: {Size}";
}