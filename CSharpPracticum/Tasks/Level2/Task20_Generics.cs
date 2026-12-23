using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 20. Обобщения: Swap&lt;T&gt;, Max&lt;T&gt; с IComparable&lt;T&gt;.</summary>
public sealed class Task20_Generics : ITask
{
    /// <inheritdoc/>
    public string Title =>
        "Обобщения: Swap<T>, Max<T> с IComparable<T>";

    /// <inheritdoc/>
    public string Description =>
        "написать обобщённые методы.";

    /// <inheritdoc/>
    public string Hint =>
        "ref, where T : IComparable<T>, CompareTo";

    /// <inheritdoc/>
    public string Expected =>
        "для трёх типов оба метода дают корректный результат.";

    /// <inheritdoc/>
    public string[] Requirements => new[]
    {
        "Swap<T>(ref T a, ref T b) — меняет значения местами.",
        "Max<T>(T a, T b) where T : IComparable<T> — возвращает большее.",
        "Продемонстрировать на int, string, double.",
        "Swap — без ограничений, Max — с ограничением.",
    };

    /// <inheritdoc/>
    public void Run()
    {
        Show(3, 8);
        Show("apple", "pear");
        Show(2.5, 1.5);
    }

    private static void Swap<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }

    private static T Max<T>(T a, T b) where T : IComparable<T>
    {
        return a.CompareTo(b) >= 0 ? a : b;
    }

    private static void Show<T>(T a, T b) where T : IComparable<T>
    {
        Console.WriteLine($"До обмена {a} и {b}");
        Swap(ref a, ref b);
        Console.WriteLine($"После обмена {a} и {b}, максимум {Max(a, b)}");
    }
}
