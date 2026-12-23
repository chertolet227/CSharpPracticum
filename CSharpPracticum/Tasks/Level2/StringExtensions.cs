using System.Text.RegularExpressions;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Добавляет три операции для строк.</summary>
public static class StringExtensions
{
    /// <summary>Разворачивает последовательность символов char.</summary>
    public static string ReverseString(this string text)
    {
        char[] chars = text.ToCharArray();
        Array.Reverse(chars);
        return new string(chars);
    }

    /// <summary>Сравнивает буквы и цифры без учёта регистра.</summary>
    public static bool IsPalindrome(this string text)
    {
        char[] chars = text.Where(c => char.IsLetterOrDigit(c)).ToArray();
        string clean = new string(chars).ToLowerInvariant();
        return clean == clean.ReverseString();
    }

    /// <summary>Считает группы подряд идущих букв и цифр.</summary>
    public static int WordCount(this string text)
    {
        return Regex.Matches(text, @"[\p{L}\p{N}]+").Count;
    }
}
