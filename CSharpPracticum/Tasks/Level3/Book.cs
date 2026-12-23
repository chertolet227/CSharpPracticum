namespace CSharpPracticum.Tasks.Level3;

/// <summary>Один физический экземпляр книги.</summary>
public sealed class Book
{
    /// <summary>Название книги.</summary>
    public string Title { get; }

    /// <summary>Автор книги.</summary>
    public string Author { get; }

    /// <summary>Можно ли выдать этот экземпляр.</summary>
    public bool IsAvailable { get; internal set; } = true;

    /// <summary>Создаёт доступный экземпляр.</summary>
    public Book(string title, string author)
    {
        Title = title;
        Author = author;
    }
}
