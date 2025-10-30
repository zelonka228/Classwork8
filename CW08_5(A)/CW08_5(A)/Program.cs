using System;
using System.Collections.Generic;
using System.Linq;

record Product(int Id, string Name, string Category, decimal Price, bool IsActive);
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
        var query = products
            .Where(p => p.IsActive && p.Price < 50)
            .OrderBy(p => p.Category)
            .ThenBy(p => p.Price)
            .Select(p => $"{p.Name} → {p.Price:C}");
        if (query.Any()) 
        {
            Console.WriteLine("Активні товари менші за 50 грн:");
            foreach (var line in query)
                Console.WriteLine(line);
        }
    }
}
