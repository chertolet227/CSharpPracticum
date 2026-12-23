using System;
using System.Collections.Generic;
using System.Text;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task07_ReverseString : ITask
{
    public string Title =>
        "Реверс строки без LINQ";

    public string Description =>
        "перевернуть введённую строку.";

    public string Hint =>
        "Обойди строку с конца циклом for, заполняя массив char[].";

    public string Expected =>
        "«abc» → «cba», «a» → «a», «» → «».";

    public string[] Requirements => new[]
    {
        "Не использовать Array.Reverse и LINQ.",
        "Реализовать через цикл for от конца к началу (или через char[] и swap).",
        "Пустая строка и строка из одного символа — обрабатываются корректно.",
    };

    public void Run()
    {
        string text = ConsoleHelper.ReadLine("Введите строку: ");
        Console.WriteLine($"Результат: «{ReverseText(text)}»");
    }

    private static string ReverseText(string text)
    {
        char[] result = new char[text.Length];
        int target = 0;
        for (int i = text.Length - 1; i >= 0; i--)
        {
            result[target] = text[i];
            target++;
        }
        return new string(result);
    }
}
