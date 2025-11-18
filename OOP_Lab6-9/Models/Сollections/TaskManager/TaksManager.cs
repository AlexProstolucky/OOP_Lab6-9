using System;
using System.Collections.Generic;
using System.Linq;

namespace OOP_HM_Lab6_9.Models.Collections.TaskManager;

public class TaskManager
{
    private readonly List<Task> _tasks = new();
    private int _nextId = 1;

    public void AddTask(string description)
    {
        var task = new Task
        {
            TaskId = _nextId++,
            Description = description
        };
        _tasks.Add(task);
        Console.WriteLine($"Завдання додано: {task}");
    }

    public bool RemoveTask(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.TaskId == id);
        if (task != null)
        {
            _tasks.Remove(task);
            Console.WriteLine($"Завдання з ID = {id} видалено.");
            return true;
        }

        Console.WriteLine($"Завдання з ID = {id} не знайдено.");
        return false;
    }

    public void DisplayAllTasks()
    {
        Console.WriteLine("\n=== СПИСОК ЗАВДАНЬ ===");
        if (!_tasks.Any())
        {
            Console.WriteLine("Список порожній.");
            return;
        }

        foreach (var task in _tasks)
            Console.WriteLine(task);
    }
}