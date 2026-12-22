using System;
using System.Collections.Generic;
using System.Text;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task01_HelloWorld : ITask
{
    public string Title =>
        "Hello, World + текущая дата";

    public string Description =>
        "вывести приветствие и текущую дату.";

    public string Hint =>
        "Console.WriteLine, DateTime.Now и ToString(\"dd.MM.yyyy\").";

    public string Expected =>
        "при запуске выводятся обе строки, дата соответствует текущей.";

    public string[] Requirements => new[]
    {
        "Использовать Console.WriteLine.",
        "Дату получить через DateTime.Now, отформатировать как dd.MM.yyyy.",
        "Вывести две строки: приветствие и дату.",
    };

    public void Run()
    {
        Console.WriteLine("Hello, World!");
        DateTime now = DateTime.Now;
        Console.WriteLine(now.ToString("dd.MM.yyyy"));
    }
}
