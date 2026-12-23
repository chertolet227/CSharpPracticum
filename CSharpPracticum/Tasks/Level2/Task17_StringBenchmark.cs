using System.Diagnostics;
using System.Text;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 17. StringBuilder vs конкатенация (замер).</summary>
public sealed class Task17_StringBenchmark : ITask
{
    /// <inheritdoc/>
    public string Title =>
        "StringBuilder vs конкатенация (замер)";

    /// <inheritdoc/>
    public string Description =>
        "сравнить производительность конкатенации через + и StringBuilder.";

    /// <inheritdoc/>
    public string Hint =>
        "System.Text.StringBuilder, System.Diagnostics.Stopwatch";

    /// <inheritdoc/>
    public string Expected =>
        "оба результата равны по содержимому, времена выведены, вывод объяснён.";

    /// <inheritdoc/>
    public string[] Requirements => new[]
    {
        "Собрать строку из 10 000 (или 100 000) чисел двумя способами.",
        "Замерить время каждого через Stopwatch.",
        "Вывести оба времени и разницу.",
        "Объяснить в комментарии, почему StringBuilder быстрее.",
    };

    /// <inheritdoc/>
    public void Run()
    {
        const int count = 10_000;
        var watch = Stopwatch.StartNew();
        string first = "";
        for (int i = 1; i <= count; i++)
        {
            first += i; // Каждый раз копируем уже набранную строку.
        }
        watch.Stop();
        double plusMs = watch.Elapsed.TotalMilliseconds;

        watch.Restart();
        var builder = new StringBuilder();
        for (int i = 1; i <= count; i++)
        {
            builder.Append(i); // Буфер растёт по мере необходимости.
        }
        string second = builder.ToString();
        watch.Stop();
        double builderMs = watch.Elapsed.TotalMilliseconds;

        Console.WriteLine($"Через +  {plusMs:F3} мс");
        Console.WriteLine($"Буфер    {builderMs:F3} мс");
        Console.WriteLine($"Разница  {plusMs - builderMs:F3} мс");
        Console.WriteLine($"Строки совпали = {first == second}");
        Console.WriteLine($"Длина = {first.Length}");
    }
}
