namespace CSharpPracticum.Tasks.Level3;

/// <summary>Читатель со списком книг на руках.</summary>
public sealed class Reader
{
    private readonly List<Book> _books = new();

    /// <summary>Имя читателя.</summary>
    public string Name { get; }

    /// <summary>Книги, которые читатель ещё не вернул.</summary>
    public IReadOnlyList<Book> BorrowedBooks => _books.AsReadOnly();

    /// <summary>Регистрирует нового читателя без выданных книг.</summary>
    public Reader(string name)
    {
        Name = name;
    }

    internal void AddBook(Book book) => _books.Add(book);

    internal bool RemoveBook(Book book) => _books.Remove(book);
}
