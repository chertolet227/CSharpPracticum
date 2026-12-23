using System.Diagnostics;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 41. Task.WhenAll — параллельно 10 задач.</summary>
public sealed class Task41_WhenAll : IAsyncTask
{
    /// <inheritdoc/>
    public string Title =>
        "Task.WhenAll — параллельно 10 задач";

    /// <inheritdoc/>
    public string Description =>
        "запустить 10 задач параллельно и сравнить с последовательным выполнением.";

    /// <inheritdoc/>
    public string Hint =>
        "В первом опыте ожидай каждую операцию сразу. Во втором создай все десять " +
        "задач до первого ожидания и вызови Task.WhenAll.";

    /// <inheritdoc/>
    public string Expected =>
        "параллельный вариант заметно быстрее, результаты одинаковые.";

    /// <inheritdoc/>
    public string[] Requirements => new[]
    {
        "Метод Task<int> WorkAsync(int id) — Task.Delay(500), возвращает id.",
        "Последовательный запуск 10 задач в цикле с await.",
        "Параллельный запуск через Task.WhenAll.",
        "Замерить время обоих вариантов через Stopwatch.",
        "Вывести оба времени и объяснить разницу.",
    };

    /// <inheritdoc/>
    public void Run() => RunAsync().GetAwaiter().GetResult();

    /// <inheritdoc/>
    public async Task RunAsync()
    {
        const int count = 10;
        var sequential = new int[count];
        var pending = new Task<int>[count];
        var timer = Stopwatch.StartNew();

        for (int i = 0; i < count; i++)
        {
            sequential[i] = await WorkAsync(i + 1);
        }
        timer.Stop();
        double sequentialMs = timer.Elapsed.TotalMilliseconds;

        timer.Restart();
        for (int i = 0; i < count; i++)
        {
            pending[i] = WorkAsync(i + 1);
        }

        int[] together = await Task.WhenAll(pending);
        timer.Stop();
        double togetherMs = timer.Elapsed.TotalMilliseconds;

        Console.WriteLine($"По очереди → {sequentialMs:F0} мс");
        Console.WriteLine($"Вместе → {togetherMs:F0} мс");
        Console.WriteLine("Результаты → " + string.Join(", ", together));
        Console.WriteLine($"Совпадают → {sequential.SequenceEqual(together)}");
        Console.WriteLine("По очереди задержки складываются,");
        Console.WriteLine("при совместном запуске они перекрываются.");
    }

    private static async Task<int> WorkAsync(int id)
    {
        await Task.Delay(500);
        return id;
    }
}
