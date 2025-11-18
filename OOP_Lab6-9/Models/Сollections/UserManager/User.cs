namespace OOP_HM_Lab6_9.Models.Collections.UserManager;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public override string ToString() => $"[ID: {Id}] {Name}";
}   