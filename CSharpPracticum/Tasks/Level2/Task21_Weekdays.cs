using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 21. enum дни недели.</summary>
public sealed class Task21_Weekdays : ITask
{
    /// <inheritdoc/>
    public string Title =>
        "enum дни недели";

    /// <inheritdoc/>
    public string Description =>
        "описать дни недели через enum и определить тип дня.";

    /// <inheritdoc/>
    public string Hint =>
        "enum, Enum.GetValues, switch, or";

    /// <inheritdoc/>
    public string Expected =>
        "для всех дней выводятся название и признак выходного.";

    /// <inheritdoc/>
    public string[] Requirements => new[]
    {
        "enum DayOfWeek { Monday, ..., Sunday }.",
        "Метод IsWeekend(DayOfWeek day) — true для субботы и воскресенья.",
        "Метод GetRussianName(DayOfWeek day) — возвращает название на русском.",
        "Продемонстрировать на всех 7 днях.",
    };

    /// <inheritdoc/>
    public void Run()
    {
        foreach (DayOfWeek day in Enum.GetValues<DayOfWeek>())
        {
            Console.WriteLine($"{GetRussianName(day)}. Выходной = {IsWeekend(day)}");
        }
    }

    private enum DayOfWeek
    {
        Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday
    }

    private static bool IsWeekend(DayOfWeek day)
    {
        return day is DayOfWeek.Saturday or DayOfWeek.Sunday;
    }

    private static string GetRussianName(DayOfWeek day)
    {
        return day switch
        {
            DayOfWeek.Monday => "Понедельник",
            DayOfWeek.Tuesday => "Вторник",
            DayOfWeek.Wednesday => "Среда",
            DayOfWeek.Thursday => "Четверг",
            DayOfWeek.Friday => "Пятница",
            DayOfWeek.Saturday => "Суббота",
            DayOfWeek.Sunday => "Воскресенье",
            _ => throw new ArgumentOutOfRangeException(nameof(day))
        };
    }
}
