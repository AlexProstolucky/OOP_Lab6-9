namespace OOP_HM_Lab6_9.Models.Collections.TaskManager;

public class Task
{
    public int TaskId { get; set; }
    public string Description { get; set; } = string.Empty;

    public override string ToString() => $"[ID: {TaskId}] {Description}";
}