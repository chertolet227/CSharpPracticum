using System.Diagnostics;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 37. Мемоизация Фибоначчи через Dictionary.</summary>
public sealed class Task37_Fibonacci : ITask
{
    /// <inheritdoc/>
    public string Title =>
        "Мемоизация Фибоначчи через Dictionary";

    /// <inheritdoc/>
    public string Description =>
        "реализовать мемоизированную функцию Фибоначчи.";

    /// <inheritdoc/>
    public string Hint =>
        "Возьми F(0) = 0 и F(1) = 1. Перед повторным вычислением проверяй " +
        "Dictionary.TryGetValue. Для времени используй Stopwatch.";

    /// <inheritdoc/>
    public string Expected =>
        "мемоизированная версия заметно быстрее, результаты совпадают.";

    /// <inheritdoc/>
    public string[] Requirements => new[]
    {
        "Обычная рекурсивная версия (для сравнения на маленьком N).",
        "Мемоизированная версия с Dictionary<int, long>.",
        "Замерить время обеих на N = 30–35 через Stopwatch.",
        "Вывести оба времени и разницу.",
    };

    /// <inheritdoc/>
    public void Run()
    {
        const int n = 32;
        var cache = new Dictionary<int, long>();
        var timer = Stopwatch.StartNew();
        long plain = Fibonacci(n);
        timer.Stop();
        double first = timer.Elapsed.TotalMilliseconds;

        timer.Restart();
        long memo = FibonacciMemo(n, cache);
        timer.Stop();
        double second = timer.Elapsed.TotalMilliseconds;

        Console.WriteLine($"Обычно → {plain} за {first:F3} мс");
        Console.WriteLine($"С кэшем → {memo} за {second:F3} мс");
        Console.WriteLine($"Разница → {first - second:F3} мс");
        Console.WriteLine($"Совпадают → {plain == memo}");
    }

    private static long Fibonacci(int n)
    {
        if (n <= 1)
        {
            return n;
        }

        return Fibonacci(n - 1) + Fibonacci(n - 2);
    }

    private static long FibonacciMemo(int n, Dictionary<int, long> cache)
    {
        if (n <= 1)
        {
            return n;
        }

        if (cache.TryGetValue(n, out long saved))
        {
            return saved;
        }

        long result = FibonacciMemo(n - 1, cache) + FibonacciMemo(n - 2, cache);
        cache[n] = result;
        return result;
    }
}
