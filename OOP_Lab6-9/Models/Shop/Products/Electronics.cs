namespace OOP_HM_Lab6_9.Models.ShopSystem.Products;

public class Electronics : Product
{
    public int MemoryGB { get; }

    public Electronics(string name, decimal price, int memoryGB) : base(name, price)
        => MemoryGB = memoryGB;

    public override decimal CalculateDiscount() => MemoryGB >= 512 ? 20 : 10;

    public override string ToString() => $"Електроніка: {base.ToString()}, пам'ять: {MemoryGB}GB";
}