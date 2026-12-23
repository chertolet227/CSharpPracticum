using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task03_Calculator : ITask
{
  
    public string Title =>
        "Калькулятор с обработкой деления на ноль";

    public string Description =>
        "принимать два числа и оператор (+ - * /), выводить результат.";

    public string Hint =>
        "double.TryParse, switch и отдельная проверка делителя.";

    public string Expected =>
        "все 4 операции работают, деление на ноль обработано, приложение не падает.";

    public string[] Requirements => new[]
    {
        "Оператор обрабатывать через switch.",
        "При делении на ноль — вывести сообщение об ошибке, не ронять приложение.",
        "Некорректный оператор — вывести «Неизвестная операция».",
        "Ввод чисел — через double.Parse или TryParse.",
    };

    public void Run()
    {
        double a = ReadNumber("Первое число: ");
        string op = ConsoleHelper.ReadLine("Операция (+ - * /): ").Trim();
        double b = ReadNumber("Второе число: ");
        double result;

        switch (op)
        {
            case "+":
                result = a + b;
                break;
            case "-":
                result = a - b;
                break;
            case "*":
                result = a * b;
                break;
            case "/":
                if (b == 0)
                {
                    Console.WriteLine("Делить на ноль нельзя.");
                    return;
                }
                result = a / b;
                break;
            default:
                Console.WriteLine("Неизвестная операция");
                return;
        }

        if (double.IsFinite(result))
        {
            Console.WriteLine($"Результат: {result}");
        }
        else
        {
            Console.WriteLine("Результат за пределами диапазона double.");
        }
    }

    private static double ReadNumber(string prompt)
    {
        while (true)
        {
            string text = ConsoleHelper.ReadLine(prompt).Replace(',', '.');
            if (double.TryParse(text, NumberStyles.Float,
                CultureInfo.InvariantCulture, out double value)
                && double.IsFinite(value))
            {
                return value;
            }

            Console.WriteLine("Введите число, например 2,5.");
        }
    }
}
