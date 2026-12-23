using System;
using System.Collections.Generic;
using System.Text;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task04_EvenOdd : ITask
{
    public string Title =>
        "Чётность числа (два способа)";

    public string Description =>
        "определить, чётное ли введённое число.";

    public string Hint =>
        "Остаток от деления %, условие if и тернарный оператор ? :.";

    public string Expected =>
        "для чётного и нечётного числа оба метода дают корректный ответ.";

    public string[] Requirements => new[]
    {
        "Способ 1: через % 2 == 0.",
        "Способ 2: через тернарный оператор ? :.",
        "Оба способа реализовать отдельными методами.",
        "Вывести результат обоих способов.",
    };

    public void Run()
    {
        int number = ConsoleHelper.ReadInt("Введите целое число: ");
        Console.WriteLine($"Через if: {CheckWithIf(number)}");
        Console.WriteLine($"Через ?: {CheckWithTernary(number)}");
    }

    private static string CheckWithIf(int number)
    {
        if (number % 2 == 0)
        {
            return "чётное";
        }

        return "нечётное";
    }

    private static string CheckWithTernary(int number)
    {
        return number % 2 == 0 ? "чётное" : "нечётное";
    }
}
