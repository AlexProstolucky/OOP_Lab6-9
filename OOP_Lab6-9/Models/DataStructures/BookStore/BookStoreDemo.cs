using System;

namespace OOP_HM_Lab6_9.Models.DataStructures.BookStore;

public static class BookStoreDemo
{
    public static void Run()
    {
        Console.Clear();
        Console.WriteLine("=== ЗАВДАННЯ 4.3 — МАГАЗИН КНИГ (Dictionary) ===\n");

        var store = new BookStoreManager();

        store.AddBook(new Book("978-0-7475-3269-5", "Гаррі Поттер і філософський камінь", "Дж. К. Ролінґ", 399.99m));
        store.AddBook(new Book("978-5-699-87315-1", "Майстер і Маргарита", "Михайло Булгаков", 299.99m));
        store.AddBook(new Book("978-0-330-28498-3", "1984", "Джордж Орвелл", 349.99m));

        store.DisplayAllBooks();

        Console.WriteLine();
        store.FindAndDisplayBook("978-5-699-87315-1");
        store.FindAndDisplayBook("999-9-9999-9999-9");

        store.RemoveBook("978-0-330-28498-3");
        store.DisplayAllBooks();
    }
}