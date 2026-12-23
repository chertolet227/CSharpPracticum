using System.Globalization;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 34. LINQ: группировка слов по первой букве.</summary>
public sealed class Task34_WordGroups : ITask
{
    /// <inheritdoc/>
    public string Title =>
        "LINQ: группировка слов по первой букве";

    /// <inheritdoc/>
    public string Description =>
        "сгруппировать слова по первой букве.";

    /// <inheritdoc/>
    public string Hint =>
        "LINQ, GroupBy, OrderBy, string.Join, StringComparer";

    /// <inheritdoc/>
    public string Expected =>
        "группы по буквам, внутри — алфавитный порядок.";

    /// <inheritdoc/>
    public string[] Requirements => new[]
    {
        "Взять список слов (10+).",
        "Сгруппировать через LINQ GroupBy(w => w[0]).",
        "Отсортировать группы по первой букве.",
        "Внутри группы — отсортировать слова.",
        "Вывести «Буква: слово1, слово2, ...».",
    };

    /// <inheritdoc/>
    public void Run()
    {
        var words = new List<string>
        {
            "арбуз", "Банан", "вишня", "айва", "груша", "абрикос",
            "брусника", "виноград", "дыня", "голубика", "барбарис",
            "  Ваниль ", "", "  "
        };
        var alphabet = StringComparer.Create(
            CultureInfo.GetCultureInfo("ru-RU"), true);

        var groups = words
            .Where(w => !string.IsNullOrWhiteSpace(w))
            .Select(w => w.Trim().ToLowerInvariant())
            .GroupBy(w => w[0])
            .OrderBy(g => g.Key.ToString(), alphabet);

        foreach (var group in groups)
        {
            var sorted = group.OrderBy(w => w, alphabet);
            char letter = char.ToUpperInvariant(group.Key);
            Console.WriteLine($"{letter}: {string.Join(", ", sorted)}");
        }
    }
}
