using System.Text;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task12_Palindrome : ITask
{
    public string Title =>
        "Палиндром (без учёта регистра/пробелов)";

    public string Description =>
        "проверить, является ли строка палиндромом.";

    public string Hint =>
        "char.IsLetterOrDigit, char.ToLowerInvariant и сравнение с двух концов.";

    public string Expected =>
        "«А роза упала на лапу Азора» → true, «hello» → false.";

    public string[] Requirements => new[]
    {
        "Игнорировать регистр (ToLower/ToUpper).",
        "Игнорировать пробелы и знаки пунктуации (или хотя бы пробелы).",
        "Не использовать LINQ Reverse.",
        "Пустая строка и строка из одного символа — палиндром.",
    };

    public void Run()
    {
        string text = ConsoleHelper.ReadLine("Введите фразу: ");
        Console.WriteLine($"Палиндром: {IsPalindrome(text)}");
    }

    private static bool IsPalindrome(string text)
    {
        StringBuilder clean = new StringBuilder();
        foreach (char symbol in text)
        {
            if (char.IsLetterOrDigit(symbol))
            {
                clean.Append(char.ToLowerInvariant(symbol));
            }
        }

        int left = 0;
        int right = clean.Length - 1;
        while (left < right)
        {
            if (clean[left] != clean[right])
            {
                return false;
            }
            left++;
            right--;
        }
        return true;
    }
}
