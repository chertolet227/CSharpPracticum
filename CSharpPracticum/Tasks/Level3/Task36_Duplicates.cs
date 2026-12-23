using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 36. Дубликаты в List (HashSet + GroupBy).</summary>
public sealed class Task36_Duplicates : ITask
{
    /// <inheritdoc/>
    public string Title =>
        "Дубликаты в List (HashSet + GroupBy)";

    /// <inheritdoc/>
    public string Description =>
        "найти дубликаты в списке чисел двумя способами.";

    /// <inheritdoc/>
    public string Hint =>
        "Заведи два множества. В первом храни все встреченные числа, во втором — " +
        "только повторные. Сверь ответ с группировкой LINQ.";

    /// <inheritdoc/>
    public string Expected =>
        "оба метода возвращают одинаковый набор дубликатов.";

    /// <inheritdoc/>
    public string[] Requirements => new[]
    {
        "Способ 1: через HashSet<int> — при добавлении проверять Contains.",
        "Способ 2: через LINQ GroupBy(x => x).Where(g => g.Count() > 1).",
        "Оба способа оформить отдельными методами.",
        "Продемонстрировать на списке с повторяющимися значениями.",
    };

    /// <inheritdoc/>
    public void Run()
    {
        var numbers = new List<int> { 4, 2, 4, 7, 2, 4, 9 };
        var first = FindWithSet(numbers);
        var second = FindWithGroups(numbers);

        Console.WriteLine("Вход → " + string.Join(", ", numbers));
        Console.WriteLine("HashSet → " + string.Join(", ", first.OrderBy(x => x)));
        Console.WriteLine("LINQ → " + string.Join(", ", second.OrderBy(x => x)));
        Console.WriteLine($"Совпадают → {first.SetEquals(second)}");
    }

    private static HashSet<int> FindWithSet(List<int> numbers)
    {
        var seen = new HashSet<int>();
        var duplicates = new HashSet<int>();

        foreach (int number in numbers)
        {
            if (seen.Contains(number))
            {
                duplicates.Add(number);
            }
            else
            {
                seen.Add(number);
            }
        }

        return duplicates;
    }

    private static HashSet<int> FindWithGroups(List<int> numbers)
    {
        return numbers.GroupBy(x => x)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToHashSet();
    }
}
