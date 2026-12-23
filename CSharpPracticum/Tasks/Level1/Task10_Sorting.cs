using System.Diagnostics;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task10_Sorting : ITask
{
    public string Title =>
        "Сортировка пузырьком + вставками";

    public string Description =>
        "отсортировать массив двумя алгоритмами.";

    public string Hint =>
        "Одинаковые копии массива, BubbleSort, InsertionSort и Stopwatch.";

    public string Expected =>
        "оба массива отсортированы одинаково, времена выведены.";

    public string[] Requirements => new[]
    {
        "Реализовать BubbleSort и InsertionSort отдельными методами.",
        "Оба — без LINQ и Array.Sort.",
        "Замерить время каждого через Stopwatch на массиве 10 000 элементов.",
        "Вывести оба времени.",
    };

    public void Run()
    {
        int[] source = new int[10_000];
        for (int i = 0; i < source.Length; i++)
        {
            source[i] = Random.Shared.Next(10_000);
        }

        int[] first = (int[])source.Clone();
        int[] second = (int[])source.Clone();

        Stopwatch timer = Stopwatch.StartNew();
        BubbleSort(first);
        timer.Stop();
        double bubbleMs = timer.Elapsed.TotalMilliseconds;

        timer.Restart();
        InsertionSort(second);
        timer.Stop();
        double insertionMs = timer.Elapsed.TotalMilliseconds;

        Console.WriteLine($"Пузырьком: {bubbleMs:F2} мс");
        Console.WriteLine($"Вставками: {insertionMs:F2} мс");
        Console.WriteLine($"Проверка: {AreSortedAndEqual(first, second)}");
    }

    private static void BubbleSort(int[] a)
    {
        for (int end = a.Length - 1; end > 0; end--)
        {
            bool swapped = false;
            for (int i = 0; i < end; i++)
            {
                if (a[i] > a[i + 1])
                {
                    (a[i], a[i + 1]) = (a[i + 1], a[i]);
                    swapped = true;
                }
            }
            if (!swapped)
            {
                break;
            }
        }
    }

    private static void InsertionSort(int[] a)
    {
        for (int i = 1; i < a.Length; i++)
        {
            int key = a[i];
            int j = i - 1;
            while (j >= 0 && a[j] > key)
            {
                a[j + 1] = a[j];
                j--;
            }
            a[j + 1] = key;
        }
    }

    private static bool AreSortedAndEqual(int[] a, int[] b)
    {
        if (a.Length != b.Length)
        {
            return false;
        }
        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] != b[i] || (i > 0 && a[i - 1] > a[i]))
            {
                return false;
            }
        }
        return true;
    }
}
