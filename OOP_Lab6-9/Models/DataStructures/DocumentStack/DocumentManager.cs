using System;
using System.Collections.Generic;

namespace OOP_HM_Lab6_9.Models.DataStructures.DocumentStack;

public class DocumentManager
{
    private readonly Stack<Document> _stack = new();

    public void PushDocument(Document doc)
    {
        _stack.Push(doc);
        Console.WriteLine($"Додано документ: {doc}");
    }

    public Document? PopDocument()
    {
        if (_stack.TryPop(out var doc))
        {
            Console.WriteLine($"Видалено верхній документ: {doc}");
            return doc;
        }
        Console.WriteLine("Стек порожній!");
        return null;
    }

    public Document? PeekDocument()
    {
        if (_stack.TryPeek(out var doc))
        {
            Console.WriteLine($"Верхній документ: {doc}");
            return doc;
        }
        Console.WriteLine("Стек порожній!");
        return null;
    }

    public void DisplayTop()
    {
        Console.WriteLine("\n=== ВЕРХНІЙ ДОКУМЕНТ У СТЕЦІ ===");
        PeekDocument();
    }
}