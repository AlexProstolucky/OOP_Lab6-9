namespace OOP_HM_Lab6_9.Models.DataStructures.DocumentStack;

public class Document
{
    public int Id { get; }
    public string Title { get; }
    public DateTime CreatedAt { get; }

    public Document(int id, string title)
    {
        Id = id;
        Title = title;
        CreatedAt = DateTime.Now;
    }

    public override string ToString() => $"[ID: {Id}] {Title} | {CreatedAt:dd.MM.yyyy HH:mm}";
}