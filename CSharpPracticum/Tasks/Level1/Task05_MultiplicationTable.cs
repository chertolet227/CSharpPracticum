using System;
using System.Collections.Generic;
using System.Text;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task05_MultiplicationTable : ITask
{
    public string Title =>
        "Таблица умножения 10×10";

    public string Description =>
        "вывести таблицу умножения 10×10.";

    public string Hint =>
        "Вложенные for, Console.Write и выравнивание {value,4}.";

    public string Expected =>
        "таблица ровная, все 100 значений на месте.";

    public string[] Requirements => new[]
    {
        "Использовать вложенные циклы for.",
        "Выровнять столбцы.",
        "Заголовки строк/столбцов — не обязательны, но приветствуются.",
    };

    public void Run()
    {
        Console.Write("   ×");
        for (int column = 1; column <= 10; column++)
        {
            Console.Write($"{column,4}");
        }
        Console.WriteLine();

        for (int row = 1; row <= 10; row++)
        {
            Console.Write($"{row,4}");
            for (int column = 1; column <= 10; column++)
            {
                Console.Write($"{row * column,4}");
            }
            Console.WriteLine();
        }
    }
}
