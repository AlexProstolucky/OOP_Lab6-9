using System;
using System.Collections.Generic;

namespace OOP_HM_Lab6_9.Models.DataStructures.BookStore;

public class BookStoreManager
{
    private readonly Dictionary<string, Book> _books = new();

    public void AddBook(Book book)
    {
        if (_books.ContainsKey(book.Isbn))
            Console.WriteLine($"Книга з ISBN {book.Isbn} вже є!");
        else
        {
            _books[book.Isbn] = book;
            Console.WriteLine($"Додано книгу: {book}");
        }
    }

    public bool RemoveBook(string isbn)
    {
        if (_books.Remove(isbn))
        {
            Console.WriteLine($"Книгу з ISBN {isbn} видалено.");
            return true;
        }
        Console.WriteLine($"Книгу з ISBN {isbn} не знайдено.");
        return false;
    }

    public void FindAndDisplayBook(string isbn)
    {
        if (_books.TryGetValue(isbn, out var book))
            Console.WriteLine($"Знайдено: {book}");
        else
            Console.WriteLine($"Книгу з ISBN {isbn} не знайдено.");
    }

    public void DisplayAllBooks()
    {
        Console.WriteLine("\n=== КАТАЛОГ КНИГ ===");
        if (_books.Count == 0)
            Console.WriteLine("Магазин порожній.");
        else
            foreach (var book in _books.Values)
                Console.WriteLine(book);
    }
}