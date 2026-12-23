using System.Globalization;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Сравнивает студентов по имени.</summary>
public sealed class ByNameComparer : IComparer<Student>
{
    private static readonly StringComparer Names =
        StringComparer.Create(CultureInfo.GetCultureInfo("ru-RU"), true);

    /// <inheritdoc/>
    public int Compare(Student? x, Student? y)
    {
        return Names.Compare(x?.Name, y?.Name);
    }
}
