using System;
using System.Collections.Generic;
using System.Linq;

namespace OOP_HM_Lab6_9.Models.Collections.UserManager;

public class UserManager
{
    private readonly List<User> _users = new();
    private int _nextId = 1;

    public void AddUser(string name)
    {
        var user = new User
        {
            Id = _nextId++,
            Name = name
        };
        _users.Add(user);
        Console.WriteLine($"Користувача додано: {user}");
    }

    public bool RemoveUser(int id)
    {
        var user = _users.FirstOrDefault(u => u.Id == id);
        if (user != null)
        {
            _users.Remove(user);
            Console.WriteLine($"Користувача з ID = {id} видалено.");
            return true;
        }

        Console.WriteLine($"Користувача з ID = {id} не знайдено.");
        return false;
    }

    public User? FindUserById(int id)
    {
        return _users.FirstOrDefault(u => u.Id == id);
    }

    public void DisplayAllUsers()
    {
        Console.WriteLine("\n=== СПИСОК КОРИСТУВАЧІВ ===");
        if (!_users.Any())
        {
            Console.WriteLine("Список порожній.");
            return;
        }

        foreach (var user in _users)
            Console.WriteLine(user);
    }
}