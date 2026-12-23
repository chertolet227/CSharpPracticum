using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 33. LINQ: сотрудники (top-3, avg по отделу, фильтр).</summary>
public sealed class Task33_Employees : ITask
{
    /// <inheritdoc/>
    public string Title =>
        "LINQ: сотрудники (top-3, avg по отделу, фильтр)";

    /// <inheritdoc/>
    public string Description =>
        "LINQ-запросы по списку сотрудников.";

    /// <inheritdoc/>
    public string Hint =>
        "LINQ, OrderByDescending, Take, GroupBy, Average, Where";

    /// <inheritdoc/>
    public string Expected =>
        "все три запроса дают корректные результаты.";

    /// <inheritdoc/>
    public string[] Requirements => new[]
    {
        "Класс Employee: Name, Age, Salary, Department.",
        "Список из 10+ сотрудников.",
        "Запросы через LINQ:",
        "топ-3 по зарплате (убывание);",
        "средняя зарплата по каждому отделу (GroupBy + Average);",
        "сотрудники старше 30 (Where).",
        "Вывести результаты.",
    };

    /// <inheritdoc/>
    public void Run()
    {
        var employees = new List<Employee>
        {
            new Employee("Анна", 28, 90_000m, "ИТ"),
            new Employee("Борис", 32, 120_000m, "ИТ"),
            new Employee("Вера", 30, 110_000m, "ИТ"),
            new Employee("Глеб", 35, 100_000m, "ИТ"),
            new Employee("Даша", 26, 60_000m, "Продажи"),
            new Employee("Егор", 42, 80_000m, "Продажи"),
            new Employee("Жанна", 31, 70_000m, "Продажи"),
            new Employee("Зоя", 29, 50_000m, "Кадры"),
            new Employee("Иван", 39, 70_000m, "Кадры"),
            new Employee("Кира", 24, 60_000m, "Кадры")
        };

        Console.WriteLine("Три наибольшие зарплаты");
        var top = employees.OrderByDescending(e => e.Salary).Take(3);
        foreach (Employee e in top)
        {
            Console.WriteLine($"{e.Name} — {e.Salary:F0}");
        }

        Console.WriteLine("Средняя зарплата по отделам");
        var groups = employees.GroupBy(e => e.Department);
        foreach (var group in groups)
        {
            decimal average = group.Average(e => e.Salary);
            Console.WriteLine($"{group.Key} — {average:F2}");
        }

        Console.WriteLine("Старше 30 лет");
        foreach (Employee e in employees.Where(e => e.Age > 30))
        {
            Console.WriteLine($"{e.Name} — {e.Age}");
        }
    }
}
