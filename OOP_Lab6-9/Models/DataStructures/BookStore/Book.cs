namespace OOP_HM_Lab6_9.Models.DataStructures.BookStore;

public class Book
{
    public string Isbn { get; }
    public string Title { get; }
    public string Author { get; }
    public decimal Price { get; }

    public Book(string isbn, string title, string author, decimal price)
    {
        Isbn = isbn;
        Title = title;
        Author = author;
        Price = price;
    }

    public override string ToString() => $"{Title} — {Author} | {Price:C} | ISBN: {Isbn}";
}