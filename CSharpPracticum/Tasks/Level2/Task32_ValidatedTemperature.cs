using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 32. Свойства с валидацией (Temperature).</summary>
public sealed class Task32_ValidatedTemperature : ITask
{
    /// <inheritdoc/>
    public string Title =>
        "Свойства с валидацией (Temperature)";

    /// <inheritdoc/>
    public string Description =>
        "класс Temperature с валидацией в set.";

    /// <inheritdoc/>
    public string Hint =>
        "get, set, value, double.IsFinite, ArgumentOutOfRangeException";

    /// <inheritdoc/>
    public string Expected =>
        "корректное значение принимается, некорректное бросает исключение, Fahrenheit " +
        "пересчитывается.";

    /// <inheritdoc/>
    public string[] Requirements => new[]
    {
        "Свойство Celsius с проверкой в set: не ниже −273.15.",
        "При некорректном значении — бросать ArgumentOutOfRangeException.",
        "Вычисляемое свойство Fahrenheit (только get).",
        "Продемонстрировать корректное и некорректное присваивание.",
    };

    /// <inheritdoc/>
    public void Run()
    {
        var temperature = new Temperature();
        foreach (double c in new[] { 0.0, 100.0, -273.15, -300.0 })
        {
            try
            {
                temperature.Celsius = c;
                Console.WriteLine($"{c:F2} °C = {temperature.Fahrenheit:F2} °F");
            }
            catch (ArgumentOutOfRangeException)
            {
                Console.WriteLine($"Недопустимая температура {c:F2} °C");
                Console.WriteLine($"Осталось {temperature.Celsius:F2} °C");
            }
        }
    }
}
