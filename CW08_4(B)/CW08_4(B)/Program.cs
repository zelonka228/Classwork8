using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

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
        Expression<Func<Product, bool>> byCategory = p => p.Category == "Книга";
        Expression<Func<Product, bool>> byPriceRange = p => p.Price >= min && p.Price <= max;
        Expression<Func<Product, bool>> onlyActive = p => p.IsActive;

        var combined = CombineAndAlso(byCategory, byPriceRange, onlyActive);
        var compiledFilter = combined.Compile();
        var result = products
            .Where(compiledFilter)
            .OrderBy(p => p.Price)
            .ThenBy(p => p.Name)
            .Select(p => new { p.Id, p.Name, p.Price });

        Console.WriteLine("Результат фільтрації через Expression:");
        foreach (var item in result)
            Console.WriteLine($"{item.Id}. {item.Name} - {item.Price:C}");
    }
    static Expression<Func<T, bool>> CombineAndAlso<T>(
        params Expression<Func<T, bool>>[] predicates)
    {
        if (predicates.Length == 0)
            throw new ArgumentException("Не передано жодного предиката.");

        var param = Expression.Parameter(typeof(T), "x");
        Expression? body = null;

        foreach (var pred in predicates)
        {
            var replaced = new ReplaceParameterVisitor(pred.Parameters[0], param)
                .Visit(pred.Body);

            body = body == null ? replaced : Expression.AndAlso(body, replaced!);
        }

        return Expression.Lambda<Func<T, bool>>(body!, param);
    }
}
public class ReplaceParameterVisitor : ExpressionVisitor
{
    private readonly ParameterExpression _oldParam;
    private readonly ParameterExpression _newParam;

    public ReplaceParameterVisitor(ParameterExpression oldParam, ParameterExpression newParam)
    {
        _oldParam = oldParam;
        _newParam = newParam;
    }
    protected override Expression VisitParameter(ParameterExpression node)
        => node == _oldParam ? _newParam : node;
}
