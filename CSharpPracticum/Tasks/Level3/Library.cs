namespace CSharpPracticum.Tasks.Level3;

/// <summary>Правила выдачи и возврата книг.</summary>
public sealed class Library
{
    private const int Limit = 3;

    /// <summary>Выдаёт доступную книгу, если лимит позволяет.</summary>
    public void Borrow(Reader reader, Book book)
    {
        if (!book.IsAvailable)
        {
            throw new InvalidOperationException("Книга уже выдана.");
        }

        if (reader.BorrowedBooks.Count >= Limit)
        {
            throw new InvalidOperationException("Лимит — три книги.");
        }

        reader.AddBook(book);
        book.IsAvailable = false;
    }

    /// <summary>Принимает книгу у того, кому её выдали.</summary>
    public void Return(Reader reader, Book book)
    {
        if (!reader.RemoveBook(book))
        {
            throw new InvalidOperationException("У читателя нет этой книги.");
        }

        book.IsAvailable = true;
    }
}
