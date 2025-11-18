namespace OOP_HM_Lab6_9.Models.ShopSystem.Products;

public interface IProduct
{
    string Name { get; }
    decimal Price { get; }
    decimal CalculateDiscount(); 
    decimal GetFinalPrice();     
}