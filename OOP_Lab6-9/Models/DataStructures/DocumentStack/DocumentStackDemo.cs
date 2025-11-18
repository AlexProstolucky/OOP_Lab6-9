using System;

namespace OOP_HM_Lab6_9.Models.DataStructures.DocumentStack;

public static class DocumentStackDemo
{
    public static void Run()
    {
        Console.Clear();
        Console.WriteLine("=== ЗАВДАННЯ 4.1 — СТЕК ДОКУМЕНТІВ ===\n");

        var manager = new DocumentManager();

        manager.PushDocument(new Document(1, "Договір оренди"));
        manager.PushDocument(new Document(2, "Акт виконаних робіт"));
        manager.PushDocument(new Document(3, "Рахунок-фактура"));

        manager.DisplayTop();

        manager.PopDocument();
        manager.DisplayTop();

        manager.PushDocument(new Document(4, "Новий договір"));
        manager.DisplayTop();
    }
}