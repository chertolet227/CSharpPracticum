using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 39. yield return — генератор чётных чисел.</summary>
public sealed class Task39_EvenNumbers : ITask
{
    /// <inheritdoc/>
    public string Title =>
        "yield return — генератор чётных чисел";

    /// <inheritdoc/>
    public string Description =>
        "реализовать генератор чётных чисел через yield return.";

    /// <inheritdoc/>
    public string Hint =>
        "Возвращай числа по одному через yield return. Поставь вывод внутри " +
        "генератора и в теле foreach, чтобы увидеть порядок выполнения.";

    /// <inheritdoc/>
    public string Expected =>
        "генератор возвращает чётные числа, ленивое выполнение видно по выводу.";

    /// <inheritdoc/>
    public string[] Requirements => new[]
    {
        "Метод IEnumerable<int> GetEvenNumbers(int max) — возвращает чётные числа до " +
        "max.",
        "Реализовать именно через yield return, без промежуточного списка.",
        "Продемонстрировать работу в foreach.",
        "Дополнительно: показать ленивость — вывести сообщение внутри генератора и " +
        "убедиться, что оно печатается по одному.",
    };

    /// <inheritdoc/>
    public void Run()
    {
        var numbers = GetEvenNumbers(8);
        Console.WriteLine("Последовательность создана.");

        foreach (int number in numbers)
        {
            Console.WriteLine($"Получили {number}");
        }
    }

    private static IEnumerable<int> GetEvenNumbers(int max)
    {
        for (long i = 0; i <= max; i += 2)
        {
            Console.WriteLine($"Готовим {i}");
            yield return (int)i;
        }
    }
}
