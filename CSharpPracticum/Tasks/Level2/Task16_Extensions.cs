using System.Text.RegularExpressions;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 16. Методы расширения для string.</summary>
public sealed class Task16_Extensions : ITask
{
    /// <inheritdoc/>
    public string Title =>
        "Методы расширения для string";

    /// <inheritdoc/>
    public string Description =>
        "написать extension-методы для string.";

    /// <inheritdoc/>
    public string Hint =>
        "StringExtensions, this string, ToCharArray, Regex.Matches";

    /// <inheritdoc/>
    public string Expected =>
        "методы вызываются как \"abc\".ReverseString() и дают корректный результат.";

    /// <inheritdoc/>
    public string[] Requirements => new[]
    {
        "Реализовать в статическом классе StringExtensions.",
        "Методы: IsPalindrome(), WordCount(), ReverseString().",
        "Методы должны быть public static с this string первым параметром.",
        "Продемонстрировать вызов на 2–3 строках.",
    };

    /// <inheritdoc/>
    public void Run()
    {
        string[] samples = { "abc", "А роза упала на лапу Азора!", "" };
        foreach (string text in samples)
        {
            Console.WriteLine($"Строка «{text}»");
            Console.WriteLine($"Палиндром = {text.IsPalindrome()}");
            Console.WriteLine($"Слов = {text.WordCount()}");
            Console.WriteLine($"Наоборот = {text.ReverseString()}");
        }
    }
}
