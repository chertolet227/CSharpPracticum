namespace CSharpPracticum.Tasks.Level2;

/// <summary>Добавляет строки в файл и закрывает поток.</summary>
public sealed class FileWriter : IDisposable
{
    private readonly StreamWriter _writer;

    /// <summary>Открывает файл для дописывания.</summary>
    public FileWriter(string path)
    {
        _writer = new StreamWriter(path, append: true);
    }

    /// <summary>Записывает одну строку.</summary>
    public void WriteLine(string text) => _writer.WriteLine(text);

    /// <summary>Заканчивает запись и закрывает поток.</summary>
    public void Dispose() => _writer.Dispose();
}
