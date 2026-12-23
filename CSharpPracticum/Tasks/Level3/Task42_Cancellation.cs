using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 42. CancellationToken — отмена через 2 сек.</summary>
public sealed class Task42_Cancellation : IAsyncTask
{
    /// <inheritdoc/>
    public string Title =>
        "CancellationToken — отмена через 2 сек";

    /// <inheritdoc/>
    public string Description =>
        "реализовать долгую операцию с поддержкой отмены.";

    /// <inheritdoc/>
    public string Hint =>
        "Источник CancellationTokenSource задаёт момент отмены. Передай его Token в " +
        "каждый Task.Delay и поймай OperationCanceledException.";

    /// <inheritdoc/>
    public string Expected =>
        "операция отменяется через 2 сек, исключение обработано, приложение не " +
        "падает.";

    /// <inheritdoc/>
    public string[] Requirements => new[]
    {
        "async Task LongOperationAsync(CancellationToken token) — цикл с " +
        "Task.Delay(500, token) 10 раз.",
        "В RunAsync задания, которое ждёт меню, создать CancellationTokenSource, " +
        "запустить операцию, отменить через 2 секунды.",
        "Обработать OperationCanceledException.",
        "Вывести «операция отменена».",
    };

    /// <inheritdoc/>
    public void Run() => RunAsync().GetAwaiter().GetResult();

    /// <inheritdoc/>
    public async Task RunAsync()
    {
        using var source = new CancellationTokenSource();
        try
        {
            Task operation = LongOperationAsync(source.Token);
            source.CancelAfter(TimeSpan.FromSeconds(2));
            await operation;
            Console.WriteLine("Все шаги выполнены.");
        }
        catch (OperationCanceledException) when (source.IsCancellationRequested)
        {
            Console.WriteLine("операция отменена");
        }
    }

    private static async Task LongOperationAsync(CancellationToken token)
    {
        for (int step = 1; step <= 10; step++)
        {
            await Task.Delay(500, token);
            Console.WriteLine($"Шаг {step} из 10");
        }
    }
}
