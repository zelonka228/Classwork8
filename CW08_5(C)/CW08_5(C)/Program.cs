using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

record Product(int Id, string Name, string Category, decimal Price, bool IsActive);

class Program
{
    static void Main()
    {
        const int N = 100_000;
        var rand = new Random();

        var products = Enumerable.Range(1, N)
            .Select(i => new Product(
                i,
                $"Продукти_{i}",
                i % 3 == 0 ? "Книга" : (i % 3 == 1 ? "Electronics" : "Іграшки"),
                (decimal)(rand.NextDouble() * 100),
                i % 7 != 0))
            .ToList();

        Console.WriteLine($"Генерація {products.Count:N0} елементів\n");

        var sw = new Stopwatch();

        sw.Start();

        var naive = products
            .Where(p => p.IsActive)
            .Where(p => p.Price < 50)
            .OrderBy(p => p.Category.ToLower()) 
            .ThenBy(p => p.Price)
            .Select(p => new { p.Id, p.Name, p.Price })
            .ToList(); 

        sw.Stop();
        Console.WriteLine($"Наївний варіант: {sw.ElapsedMilliseconds} ms, {naive.Count} елементів");


        sw.Restart();

        var activeCategories = new HashSet<string>(products
            .Where(p => p.IsActive)
            .Select(p => p.Category));

        var optimized = products
            .Where(p => activeCategories.Contains(p.Category) && p.Price < 50)
            .OrderBy(p => p.Category, StringComparer.OrdinalIgnoreCase)
            .ThenBy(p => p.Price)
            .Select(p => new { p.Id, p.Name, p.Price })
            .ToList(); 

        sw.Stop();
        Console.WriteLine($"Оптимізований варіант: {sw.ElapsedMilliseconds} ms, {optimized.Count} елементів\n");

        Console.WriteLine("Press any Key.....");
        Console.ReadKey();
    }
}
