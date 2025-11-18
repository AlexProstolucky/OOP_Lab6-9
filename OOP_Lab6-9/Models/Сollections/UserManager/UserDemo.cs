using System;

namespace OOP_HM_Lab6_9.Models.Collections.UserManager;

public static class UserDemo
{
    public static void Run()
    {
        Console.Clear();
        Console.WriteLine("=== ЗАВДАННЯ 2: Управління списком користувачів ===\n");

        var manager = new UserManager();

        manager.AddUser("Олег");
        manager.AddUser("Марія");
        manager.AddUser("Іван");

        manager.DisplayAllUsers();

        Console.WriteLine("\nПошук користувача з ID = 2:");
        var found = manager.FindUserById(2);
        Console.WriteLine(found != null ? $"Знайдено: {found}" : "Не знайдено");

        Console.WriteLine("\nВидаляємо користувача з ID = 1...");
        manager.RemoveUser(1);

        manager.DisplayAllUsers();

        Console.WriteLine("\nТестування завершено.");
    }
}