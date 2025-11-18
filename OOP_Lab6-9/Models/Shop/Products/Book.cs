namespace OOP_HM_Lab6_9.Models.ShopSystem.Products;

public class Book : Product
{
    public int Pages { get; }

    public Book(string name, decimal price, int pages) : base(name, price)
        => Pages = pages;

    public override decimal CalculateDiscount() => Pages > 500 ? 15 : 5;

    public override string ToString() => $"Книга: {base.ToString()}, сторінок: {Pages}";
}