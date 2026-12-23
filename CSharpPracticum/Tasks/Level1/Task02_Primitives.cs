using System;
using System.Collections.Generic;
using System.Text;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task02_Primitives : ITask
{
    public string Title =>
        "Переменные примитивных типов";

    public string Description =>
        "объявить переменные всех примитивных типов и вывести их значения и типы.";

    public string Hint =>
        "Объяви восемь переменных. Для каждой вызови GetType().Name.";

    public string Expected =>
        "по каждой переменной в консоли есть строка «имя = значение (тип)».";

    public string[] Requirements => new[]
    {
        "Объявить минимум: int, long, double, float, decimal, bool, char, string.",
        "Для каждой переменной вывести значение и GetType().Name.",
        "decimal — с суффиксом m, float — с f.",
    };

    public void Run()
    {
        int count = 12;
        long distance = 5_000_000_000L;
        double height = 1.92;
        float speed = 3.5f;
        decimal price = 99.90m;
        bool isOpen = true;
        char grade = 'A';
        string city = "Оренбург";

        Print(nameof(count), count);
        Print(nameof(distance), distance);
        Print(nameof(height), height);
        Print(nameof(speed), speed);
        Print(nameof(price), price);
        Print(nameof(isOpen), isOpen);
        Print(nameof(grade), grade);
        Print(nameof(city), city);
    }

    private static void Print(string name, object value)
    {
        Console.WriteLine($"{name} = {value} ({value.GetType().Name})");
    }
}
