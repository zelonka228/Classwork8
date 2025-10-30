using System;
using System.Collections.Generic;
using System.Linq;

namespace L08_01_ConsoleApp
{
    public record Student(string Name, string Group, int Avg, bool IsActive);
    internal class Program
    {
        static void Main()
        {
            var students = new List<Student>
            {
                new("Anna", "TEST-1", 96, true),
                new("Ivan",  "TEST-2", 87, false),
                new("Oleh","TEST-2", 43, true),
                new("Ira", "TEST-1", 78, false),
                new("Maria", "TEST-1", 83, true),
                new("Dmytro", "TEST-2", 90, false),
                new("Svitlana", "TEST-1", 88, true),
                new("Petro", "TEST-1", 81, false),
            };
            var query = students
                .Where(s => s.IsActive && s.Avg >= 80)
                .OrderByDescending(s => s.Avg)
                .ThenBy(s => s.Name)
                .Select(s => new { s.Name, s.Avg });
            Console.WriteLine("Активні студенти з середнім 80:\n");

            var groupStats =
              from s in students
              group s by s.Group into g
              select new
              {
                  Group = g.Key,
                  Count = g.Count(),
                  AvgGroup = g.Average(st => st.Avg)
              } into result
              orderby result.AvgGroup descending
              select result;

            foreach (var s in query)
            {
                Console.WriteLine("------------");
                Console.WriteLine($"Ім'я: {s.Name} ");
                Console.WriteLine($"Середній бал: {s.Avg}");
                Console.WriteLine("------------\n");
            }

            Console.WriteLine("Аналітика за групами:\n");

            foreach (var g in groupStats)
            {
                Console.WriteLine("------------");
                Console.WriteLine($"Група: {g.Group}");
                Console.WriteLine($"Кількість студентів: {g.Count}");
                Console.WriteLine($"Середній бал групи: {g.AvgGroup}");
                Console.WriteLine("------------");
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}
