using System.Globalization;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 27. IComparable / IComparer&lt;T&gt; для Student.</summary>
public sealed class Task27_StudentSorting : ITask
{
    /// <inheritdoc/>
    public string Title =>
        "IComparable / IComparer<T> для Student";

    /// <inheritdoc/>
    public string Description =>
        "научить Student сортироваться.";

    /// <inheritdoc/>
    public string Hint =>
        "IComparable<Student>, IComparer<Student>, List.Sort";

    /// <inheritdoc/>
    public string Expected =>
        "два разных порядка сортировки корректны.";

    /// <inheritdoc/>
    public string[] Requirements => new[]
    {
        "Класс Student: Name, AverageGrade.",
        "Реализовать IComparable<Student> — сортировка по среднему баллу (по " +
        "убыванию).",
        "Реализовать IComparer<Student> ByNameComparer — сортировка по имени.",
        "Продемонстрировать обе сортировки на List<Student>.",
    };

    /// <inheritdoc/>
    public void Run()
    {
        var students = new List<Student>
        {
            new Student("Вера", 4.5), new Student("Анна", 4.1),
            new Student("Борис", 4.9)
        };
        students.Sort();
        Print("По убыванию балла", students);
        students.Sort(new ByNameComparer());
        Print("По имени", students);
    }

    private static void Print(string title, IEnumerable<Student> students)
    {
        Console.WriteLine(title);
        foreach (Student student in students)
        {
            Console.WriteLine($"{student.Name} = {student.AverageGrade:F1}");
        }
    }
}
