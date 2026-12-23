using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 22. params-метод + перегрузка.</summary>
public sealed class Task22_ParamsSum : ITask
{
    /// <inheritdoc/>
    public string Title =>
        "params-метод + перегрузка";

    /// <inheritdoc/>
    public string Description =>
        "написать метод суммы с params и его перегрузку.";

    /// <inheritdoc/>
    public string Hint =>
        "params int[], IEnumerable<int>, foreach. Одинаковые сигнатуры дают CS0111.";

    /// <inheritdoc/>
    public string Expected =>
        "получены суммы 6, 6 и 0. Модификатор params не меняет сигнатуру.";

    /// <inheritdoc/>
    public string[] Requirements => new[]
    {
        "Sum(params int[] numbers) — сумма произвольного числа чисел.",
        "Для массива работает тот же params-метод. Вторая перегрузка должна иметь " +
        "иной тип параметра.",
        "Продемонстрировать: Sum(1, 2, 3), Sum(new[] {1, 2, 3}), Sum().",
        "Пустой вызов — вернуть 0.",
    };

    /// <inheritdoc/>
    public void Run()
    {
        Console.WriteLine(Sum(1, 2, 3));
        Console.WriteLine(Sum(new[] { 1, 2, 3 }));
        Console.WriteLine(Sum());
        Console.WriteLine(Sum(new List<int> { 1, 2, 3 }));
    }

    // Модификатор params не отличает сигнатуру от Sum(int[]).
    private static long Sum(params int[] numbers)
    {
        return Sum((IEnumerable<int>)numbers);
    }

    private static long Sum(IEnumerable<int> numbers)
    {
        long total = 0;
        foreach (int number in numbers)
        {
            total += number;
        }
        return total;
    }
}
