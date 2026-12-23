namespace CSharpPracticum.Tasks.Level2;

/// <summary>Сотрудник для запросов по отделу, возрасту и зарплате.</summary>
public sealed class Employee(
    string name, int age, decimal salary, string department)
{
    /// <summary>Имя сотрудника.</summary>
    public string Name { get; } = name;

    /// <summary>Возраст в полных годах.</summary>
    public int Age { get; } = age;

    /// <summary>Зарплата сотрудника.</summary>
    public decimal Salary { get; } = salary;

    /// <summary>Название отдела.</summary>
    public string Department { get; } = department;
}
