using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 28. Equals / GetHashCode для Point.</summary>
public sealed class Task28_PointEquality : ITask
{
    /// <inheritdoc/>
    public string Title =>
        "Equals / GetHashCode для Point";

    /// <inheritdoc/>
    public string Description =>
        "переопределить Equals и GetHashCode для класса Point(x, y).";

    /// <inheritdoc/>
    public string Hint =>
        "IEquatable<Point>, Equals, HashCode.Combine, HashSet<Point>";

    /// <inheritdoc/>
    public string Expected =>
        "HashSet содержит уникальные точки, Equals возвращает true для одинаковых " +
        "координат.";

    /// <inheritdoc/>
    public string[] Requirements => new[]
    {
        "Переопределить Equals(object) и GetHashCode().",
        "Реализовать IEquatable<Point>.",
        "Проверить: две точки с одинаковыми координатами равны.",
        "Проверить в HashSet<Point>: добавление дубликата не увеличивает Count.",
    };

    /// <inheritdoc/>
    public void Run()
    {
        var a = new Point(2, 3);
        var b = new Point(2, 3);
        var c = new Point(3, 2);

        Console.WriteLine($"Равны = {a.Equals(b)}");
        Console.WriteLine($"Через object = {a.Equals((object)b)}");
        Console.WriteLine($"Хеши равны = {a.GetHashCode() == b.GetHashCode()}");

        var points = new HashSet<Point> { a };
        Console.WriteLine($"Добавили копию = {points.Add(b)}");
        Console.WriteLine($"После копии = {points.Count}");
        points.Add(c);
        Console.WriteLine($"После другой точки = {points.Count}");
    }
}
