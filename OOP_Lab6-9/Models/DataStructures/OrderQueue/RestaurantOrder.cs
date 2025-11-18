namespace OOP_HM_Lab6_9.Models.DataStructures.OrderQueue;

public class RestaurantOrder
{
    public int OrderNumber { get; }
    public string CustomerName { get; }
    public string Dish { get; }
    public DateTime OrderTime { get; }

    public RestaurantOrder(int number, string name, string dish)
    {
        OrderNumber = number;
        CustomerName = name;
        Dish = dish;
        OrderTime = DateTime.Now;
    }

    public override string ToString() => $"#{OrderNumber} | {CustomerName} — {Dish} | {OrderTime:HH:mm}";
}