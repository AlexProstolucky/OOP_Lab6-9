using System;
using System.Collections.Generic;
using System.Linq;

namespace OOP_HM_Lab6_9.Models.ShopSystem.Products;

public class ProductCatalog
{
    public IReadOnlyList<IProduct> Products => _products.AsReadOnly();

    private readonly List<IProduct> _products = new();

    public void Add(IProduct product)
    {
        if (product == null) throw new ArgumentNullException(nameof(product));
        _products.Add(product);
    }

    public void DisplayAll()
    {
        Console.WriteLine("\n=== КАТАЛОГ ТОВАРІВ ===");
        if (!_products.Any())
        {
            Console.WriteLine("Каталог порожній.");
            return;
        }

        foreach (var p in _products)
            Console.WriteLine(p);

        Console.WriteLine($"Загальна вартість зі знижками: {GetTotalPrice():C}");
    }

    public decimal GetTotalPrice<T>(IEnumerable<T> items) where T : IProduct
        => items.Sum(p => p.GetFinalPrice());

    public decimal GetTotalPrice() => GetTotalPrice(_products);
}