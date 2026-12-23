using System.Text.RegularExpressions;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task13_WordCounter : ITask
{
    public string Title =>
        "Счётчик вхождений слов в тексте (Dictionary)";

    public string Description =>
        "посчитать, сколько раз каждое слово встречается в тексте.";

    public string Hint =>
        "Dictionary<string, int>, Regex.Matches, TryGetValue и OrderByDescending.";

    public string Expected =>
        "для тестового текста счётчики верны, сортировка по убыванию.";

    public string[] Requirements => new[]
    {
        "Использовать Dictionary<string, int>.",
        "Разбить текст на слова (по пробелам и знакам пунктуации).",
        "Привести слова к нижнему регистру.",
        "Вывести пары «слово → количество», отсортированные по убыванию количества.",
    };

    public void Run()
    {
        string text = ConsoleHelper.ReadLine("Введите текст: ");
        Dictionary<string, int> counts = CountWords(text);
        if (counts.Count == 0)
        {
            Console.WriteLine("В тексте нет слов.");
            return;
        }

        var sorted = counts.OrderByDescending(pair => pair.Value)
            .ThenBy(pair => pair.Key);

        foreach (var pair in sorted)
        {
            Console.WriteLine($"{pair.Key} → {pair.Value}");
        }
    }

    private static Dictionary<string, int> CountWords(string text)
    {
        var counts = new Dictionary<string, int>();
        string lower = text.ToLowerInvariant();
        foreach (Match match in Regex.Matches(lower, @"[\p{L}\p{Nd}]+"))
        {
            string word = match.Value;
            counts.TryGetValue(word, out int previous);
            counts[word] = previous + 1;
        }
        return counts;
    }
}
