using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 23. Nullable-типы, ??, ?..</summary>
public sealed class Task23_NullableValues : ITask
{
    /// <inheritdoc/>
    public string Title =>
        "Nullable-типы, ??, ?.";

    /// <inheritdoc/>
    public string Description =>
        "продемонстрировать работу с nullable.";

    /// <inheritdoc/>
    public string Hint =>
        "int?, TryGetValue, ??, ?., HasValue, Value";

    /// <inheritdoc/>
    public string Expected =>
        "все три оператора задействованы, null обработан без падения.";

    /// <inheritdoc/>
    public string[] Requirements => new[]
    {
        "Метод int? FindValue(string key) — возвращает null, если ключа нет.",
        "Использовать ?? для значения по умолчанию.",
        "Использовать ?. для безопасного доступа к свойству объекта, который может " +
        "быть null.",
        "Использовать HasValue / Value с проверкой.",
        "Продемонстрировать на примере с найденным и ненайденным ключом.",
    };

    /// <inheritdoc/>
    public void Run()
    {
        foreach (string key in new[] { "баллы", "штраф", "бонус" })
        {
            int? result = FindValue(key);
            int number = result ?? -1;
            string? text = result?.ToString();
            int length = text?.Length ?? 0;
            Console.WriteLine($"{key} = {number}, длина записи = {length}");
            if (result.HasValue)
            {
                Console.WriteLine($"Найдено {result.Value}");
            }
            else
            {
                Console.WriteLine("Ключ отсутствует");
            }
        }
    }

    private static readonly Dictionary<string, int> Values = new()
    {
        ["баллы"] = 42,
        ["штраф"] = 0
    };

    private static int? FindValue(string key)
    {
        return Values.TryGetValue(key, out int value) ? value : null;
    }
}
