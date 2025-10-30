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
}

class Program
{
    static void Main()
    {
        string? text = "  Це   приклад   тексту   з   Повторними   пробілами , а може і ні :)   ";
        var result = text
            .OrEmpty()
            .NormalizeSpaces()
            .Words()
            .Distinct()
            .OrderBy(w => w);

        Console.WriteLine("Впорядковані слова:");
        foreach (var word in result)
            Console.WriteLine(word);
    }
}
