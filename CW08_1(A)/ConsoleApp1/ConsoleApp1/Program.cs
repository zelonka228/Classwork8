using System;
using System.Collections.Generic;
using System.Linq;

namespace L08_01_ConsoleApp
{
    public record Student(string Name, int Avg, bool IsActive);

    internal class Program
    {
        static void Main()
        {
            var students = new List<Student>
            {
                new("Anna", 96, true),
                new("Ivan", 87, false),
                new("Oleh", 43, true),
                new("Ira",  78, false),
                new("Maria", 83, true),
                new("Dmytro", 90, false),
                new("Svitlana", 88, true),
                new("Petro", 81, false),
            };
            var query = students
                .Where(s => s.IsActive && s.Avg >= 80)
                .OrderByDescending(s => s.Avg)
                .ThenBy(s => s.Name)
                .Select(s => new { s.Name, s.Avg });
            Console.WriteLine("Активні студенти з середнім 80:\n");

            foreach (var s in query)
            {
                Console.WriteLine($"Ім'я: {s.Name} ");
                Console.WriteLine($"Середній бал: {s.Avg}");
                Console.WriteLine("------------");
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}
