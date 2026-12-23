using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 18. TryParse vs try/catch.</summary>
public sealed class Task18_ParseNumbers : ITask
{
    /// <inheritdoc/>
    public string Title =>
        "TryParse vs try/catch";

    /// <inheritdoc/>
    public string Description =>
        "сравнить два способа обработки некорректного ввода числа.";

    /// <inheritdoc/>
    public string Hint =>
        "int.TryParse, out, int.Parse, FormatException, OverflowException";

    /// <inheritdoc/>
    public string Expected =>
        "для «abc» оба метода не роняют программу, для «123» оба возвращают 123.";

    /// <inheritdoc/>
    public string[] Requirements => new[]
    {
        "Способ 1: int.TryParse — вернуть bool + значение через out.",
        "Способ 2: int.Parse внутри try/catch — ловить FormatException.",
        "Оба оформить отдельными методами.",
        "Продемонстрировать на корректном и некорректном вводе.",
    };

    /// <inheritdoc/>
    public void Run()
    {
        foreach (string text in new[] { "123", "abc", "0", "2147483648" })
        {
            bool ok1 = TryRead(text, out int a);
            bool ok2 = ParseWithCatch(text, out int b);
            Console.WriteLine($"Ввод «{text}»");
            Console.WriteLine($"TryParse = {ok1}, значение = {a}");
            Console.WriteLine($"Parse    = {ok2}, значение = {b}");
        }
    }

    private static bool TryRead(string text, out int number)
    {
        return int.TryParse(text, out number);
    }

    private static bool ParseWithCatch(string text, out int number)
    {
        try
        {
            number = int.Parse(text);
            return true;
        }
        catch (FormatException)
        {
            number = 0;
            return false;
        }
        catch (OverflowException)
        {
            number = 0;
            return false;
        }
    }
}
