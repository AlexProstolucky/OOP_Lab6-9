using System;

namespace OOP_HM_Lab6_9.Models.Collections.TaskManager;

public static class TaskDemo
{
    public static void Run()
    {
        Console.Clear();
        Console.WriteLine("=== ЗАВДАННЯ 1: Керування списком завдань ===\n");

        var manager = new TaskManager();

        manager.AddTask("Вивчити C#");
        manager.AddTask("Зробити лабораторну");
        manager.AddTask("Піти на прогулянку");

        manager.DisplayAllTasks();

        Console.WriteLine("\nВидаляємо завдання з ID = 2...");
        manager.RemoveTask(2);

        manager.DisplayAllTasks();

        Console.WriteLine("\nТестування завершено.");
    }
}