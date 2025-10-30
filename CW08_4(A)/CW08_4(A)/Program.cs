using System;
using System.Collections.Generic;
using System.Linq;


public record Product(int Id, string Name, string Category, decimal Price, bool IsActive);

class Program
{
    static void Main()
    {
        var products = new List<Product>
        {
            new(1, "C# для чайников", "Книга", 45.5m, true),
            new(2, "Компьютерная мышь", "Электроника", 35.0m, true),
            new(3, "Ведьмак", "Книга", 15.0m, true),
            new(4, "USB Кабель", "Электроника", 5.5m, false),
            new(5, "Как быть крутым", "Книга", 55.0m, true)
        };

        decimal min = 10, max = 50;
        Func<Product, bool> filter = p =>
            p.IsActive &&
            p.Category == "Книга" &&
            p.Price >= min && p.Price <= max;
        var result = products
            .Where(filter)
            .OrderBy(p => p.Price)
            .ThenBy(p => p.Name)
            .Select(p => new { p.Id, p.Name, p.Price });

        Console.WriteLine("Активні книги у діапазоні цін:");
        foreach (var item in result)
            Console.WriteLine($"{item.Id}. {item.Name} - {item.Price:C}");
    }
}
