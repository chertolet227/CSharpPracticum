using System;
using System.Collections.Generic;
using System.Text;
using CSharpPracticum.Common;
namespace CSharpPracticum.Tasks.Level1;
public sealed class Task06_DigitSum : ITask
{
    public string Title =>
        "Сумма цифр числа (строка + арифметика)";

    public string Description =>
        "найти сумму цифр введённого числа (например, 1234 → 10).";

    public string Hint =>
        "Math.Abs, ToString и int.Parse для первого способа, % и / для второго.";

    public string Expected =>
        "оба метода дают одинаковый результат на 3+ разных числах, включая " +
        "отрицательное.";

    public string[] Requirements => new[]
    {
        "Способ 1 (строка): число → ToString() → пройти по символам → int.Parse " +
        "каждой цифры.",
        "Способ 2 (арифметика): цикл while (n > 0) { sum += n % 10; n /= 10; }.",
        "Оба способа оформить отдельными методами.",
        "Отрицательные числа — брать модуль.",
    };

    public void Run()
    {
        int input = ConsoleHelper.ReadInt("Введите целое число: ");
        long number = Math.Abs((long)input);
        Console.WriteLine($"По символам: {SumAsText(number)}");
        Console.WriteLine($"Арифметически: {SumByDivision(number)}");
    }

    private static int SumAsText(long number)
    {
        int sum = 0;
        foreach (char digit in number.ToString())
        {
            sum += int.Parse(digit.ToString());
        }
        return sum;
    }

    private static int SumByDivision(long n)
    {
        int sum = 0;
        while (n > 0)
        {
            sum += (int)(n % 10);
            n /= 10;
        }
        return sum;
    }
}
