using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task09_ArrayStats : ITask
{
    public string Title =>
        "Массивы: min/max/sum/avg";

    public string Description =>
        "для массива чисел найти минимум, максимум, сумму и среднее.";

    public string Hint =>
        "Проверь Length, перебери элементы вручную и вычисли среднее через double.";

    public string Expected =>
        "все 4 значения выводятся, совпадают с ожидаемыми.";

    public string[] Requirements => new[]
    {
        "Заполнить массив (например, случайными числами 1–100, размер 20).",
        "Реализовать без LINQ (Min/Max/Sum/Average запрещены).",
        "Оформить 4 отдельных метода.",
        "Пустой массив — обработать (вернуть ошибку или 0, но не падать).",
    };

    public void Run()
    {
        int[] numbers = new int[20];
        for (int i = 0; i < numbers.Length; i++)
        {
            numbers[i] = Random.Shared.Next(1, 101);
        }

        PrintStats(numbers);
        PrintStats(new[] { -5, 2, 4, 9 });
        PrintStats(Array.Empty<int>());
    }

    private static void PrintStats(int[] values)
    {
        Console.WriteLine($"Массив: [{string.Join(", ", values)}]");
        if (values.Length == 0)
        {
            Console.WriteLine("Массив пуст. Для отчёта выведем нули.");
        }
        Console.WriteLine($"Минимум: {FindMin(values)}");
        Console.WriteLine($"Максимум: {FindMax(values)}");
        Console.WriteLine($"Сумма: {GetSum(values)}");
        Console.WriteLine($"Среднее: {GetAverage(values)}");
    }

    private static int FindMin(int[] values)
    {
        if (values.Length == 0)
        {
            return 0;
        }

        int min = values[0];
        foreach (int value in values)
        {
            if (value < min)
            {
                min = value;
            }
        }
        return min;
    }

    private static int FindMax(int[] values)
    {
        if (values.Length == 0)
        {
            return 0;
        }

        int max = values[0];
        foreach (int value in values)
        {
            if (value > max)
            {
                max = value;
            }
        }
        return max;
    }

    private static long GetSum(int[] values)
    {
        long sum = 0;
        foreach (int value in values)
        {
            sum += value;
        }
        return sum;
    }

    private static double GetAverage(int[] values)
    {
        if (values.Length == 0)
        {
            return 0;
        }
        return (double)GetSum(values) / values.Length;
    }
}
