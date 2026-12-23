using System.Globalization;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Студент с сортировкой по убыванию балла.</summary>
public sealed class Student(string name, double grade) : IComparable<Student>
{
    /// <summary>Имя студента.</summary>
    public string Name { get; } = name;

    /// <summary>Средний балл.</summary>
    public double AverageGrade { get; } = grade;

    /// <inheritdoc/>
    public int CompareTo(Student? other)
    {
        if (other is null)
        {
            return 1;
        }
        return other.AverageGrade.CompareTo(AverageGrade);
    }
}
