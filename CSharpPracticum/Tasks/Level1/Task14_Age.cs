using System.Globalization;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task14_Age : ITask
{
    public string Title =>
        "Возраст по дате рождения";

    public string Description =>
        "по дате рождения вычислить точный возраст в годах, месяцах и днях.";

    public string Hint =>
        "DateTime.TryParseExact, DateTime.Today, AddMonths и разность дат.";

    public string Expected =>
        "для даты в прошлом и для сегодняшней даты возраст корректен.";

    public string[] Requirements => new[]
    {
        "Ввод даты через DateTime.TryParse (или TryParseExact).",
        "Учесть, что день рождения в этом году мог ещё не наступить.",
        "Вывести «X лет, Y месяцев, Z дней».",
        "Некорректная дата — сообщение об ошибке, не падать.",
    };

    public void Run()
    {
        string text = ConsoleHelper.ReadLine("Дата рождения (дд.мм.гггг): ");
        DateTime today = DateTime.Today;

        if (!DateTime.TryParseExact(text.Trim(), "dd.MM.yyyy",
            CultureInfo.InvariantCulture, DateTimeStyles.None,
            out DateTime birth))
        {
            Console.WriteLine("Некорректная дата. Пример: 05.03.2005.");
            return;
        }
        if (birth > today)
        {
            Console.WriteLine("Дата рождения не может быть в будущем.");
            return;
        }

        var age = CalculateAge(birth, today);
        Console.WriteLine($"{age.Years} лет, {age.Months} месяцев, " +
            $"{age.Days} дней");
    }

    private static (int Years, int Months, int Days) CalculateAge(
        DateTime birth, DateTime today)
    {
        int months = (today.Year - birth.Year) * 12
            + today.Month - birth.Month;

        if (birth.AddMonths(months) > today)
        {
            months--;
        }

        DateTime anniversary = birth.AddMonths(months);
        int days = (today - anniversary).Days;
        return (months / 12, months % 12, days);
    }
}
