using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

record Customer(int Id, string Name);
record Order(int Id, int CustomerId, decimal Amount);

class Program
{
    static void Main()
    {
        var customers = new List<Customer>
        {
            new(1, "Вовчик"),
            new(2, "Данил"),
            new(3, "Роман")
        };

        var orders = new List<Order>
        {
            new(1, 1, 120m),
            new(2, 1, 55m),
            new(3, 2, 200m),
            new(4, 3, 75m),
            new(5, 3, 25m)
        };

        Console.WriteLine("Порівняння наївного та оптимізованого варіанта:\n");

        var sw = Stopwatch.StartNew();
        var naive = customers
            .Where(c => orders.Any(o => o.CustomerId == c.Id))
            .Select(c => new
            {
                c.Name,
                Total = orders.Where(o => o.CustomerId == c.Id).Sum(o => o.Amount)
            })
            .ToList();
        sw.Stop();
        Console.WriteLine($"Наївний: {sw.ElapsedTicks}");
        sw.Restart();
        var orderLookup = orders.ToLookup(o => o.CustomerId);
        var fast = customers
            .Where(c => orderLookup.Contains(c.Id))
            .Select(c => new
            {
                c.Name,
                Total = orderLookup[c.Id].Sum(o => o.Amount)
            })
            .ToList();

        sw.Stop();
        Console.WriteLine($"Оптимізований: {sw.ElapsedTicks} \n");

        Console.WriteLine("Суми замовлень:");
        foreach (var c in fast)
            Console.WriteLine($"{c.Name} → {c.Total:C}");
    }
}
