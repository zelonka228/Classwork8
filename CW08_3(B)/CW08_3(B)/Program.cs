using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

public static class StringExtensions
{
    public static string OrEmpty(this string? source)
        => source ?? string.Empty;

    public static string NormalizeSpaces(this string? source)
    {
        if (string.IsNullOrWhiteSpace(source))
            return string.Empty;
        return Regex.Replace(source.Trim(), @"\s+", " ");
    }
    public static IEnumerable<string> Words(this string? source)
    {
        if (string.IsNullOrWhiteSpace(source))
            return Enumerable.Empty<string>();

        return source
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(w => w.ToLowerInvariant());
    }
    public static string Truncate(this string? source, int max)
    {
        if (string.IsNullOrEmpty(source))
            return string.Empty;
        if (max <= 0) return string.Empty;
        return source.Length <= max ? source : source.Substring(0, max);
    }
    public static string Capitalize(this string? source)
    {
        if (string.IsNullOrWhiteSpace(source))
            return string.Empty;

        var trimmed = source.Trim();
        return char.ToUpper(trimmed[0]) + trimmed.Substring(1).ToLower();
    }
    public static Dictionary<string, int> WordFrequency(this string? source)
    {
        return source
            .OrEmpty()
            .NormalizeSpaces()
            .Words()
            .GroupBy(w => w)
            .ToDictionary(g => g.Key, g => g.Count());
    }
}
class Program
{
    static void Main()
    {
        string? text = "  Тестовий текст який я написав для перевірки  <3";

       
        var normalized = text.OrEmpty()
                             .NormalizeSpaces()
                             .Capitalize()
                             .Truncate(50);

        Console.WriteLine($"Нормалізований: \"{normalized}\"");

        var frequency = text.WordFrequency();

        Console.WriteLine("\nЧастотний словник:");
        foreach (var kv in frequency.OrderByDescending(kv => kv.Value))
            Console.WriteLine($"{kv.Key} → {kv.Value}");
    }
}
