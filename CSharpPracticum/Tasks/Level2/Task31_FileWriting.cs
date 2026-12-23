using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 31. IDisposable + using.</summary>
public sealed class Task31_FileWriting : ITask
{
    /// <inheritdoc/>
    public string Title =>
        "IDisposable + using";

    /// <inheritdoc/>
    public string Description =>
        "реализовать IDisposable для класса, работающего с файлом.";

    /// <inheritdoc/>
    public string Hint =>
        "IDisposable, StreamWriter, using, Path.GetFullPath";

    /// <inheritdoc/>
    public string Expected =>
        "файл закрывается после выхода из using, повторная запись не падает.";

    /// <inheritdoc/>
    public string[] Requirements => new[]
    {
        "Класс FileWriter с полем StreamWriter.",
        "Реализовать Dispose() (закрыть StreamWriter).",
        "Продемонстрировать использование через using.",
        "Дополнительно: продемонстрировать using-декларацию (C# 8+, using var).",
    };

    /// <inheritdoc/>
    public void Run()
    {
        string path = Path.GetFullPath("writer-demo.txt");
        Console.WriteLine($"Файл {path}");
        try
        {
            using (var first = new FileWriter(path))
            {
                first.WriteLine("Первая запись");
            }

            using var second = new FileWriter(path);
            second.WriteLine("Вторая запись");
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"Нет доступа к файлу. {ex.Message}");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Ошибка записи. {ex.Message}");
        }
    }
}
