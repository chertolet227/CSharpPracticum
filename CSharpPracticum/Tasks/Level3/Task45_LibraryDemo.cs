using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 45. Мини-проект «Библиотека» + юнит-тесты.</summary>
public sealed class Task45_LibraryDemo : ITask
{
    /// <inheritdoc/>
    public string Title =>
        "Мини-проект «Библиотека» + юнит-тесты";

    /// <inheritdoc/>
    public string Description =>
        "классы библиотеки + тесты.";

    /// <inheritdoc/>
    public string Hint =>
        "Храни книги читателя в закрытом списке. В Library проверяй доступность и " +
        "лимит до изменения данных. Каждый тест xUnit должен начинаться с чистого " +
        "состояния.";

    /// <inheritdoc/>
    public string Expected =>
        "тесты зелёные, покрыты выдача, возврат, лимит, ошибки.";

    /// <inheritdoc/>
    public string[] Requirements => new[]
    {
        "Классы: Book (Title, Author, IsAvailable), Reader (Name, BorrowedBooks), " +
        "Library (выдача/возврат).",
        "Логика: выдача книги читателю, возврат, лимит (не больше 3 книг на " +
        "читателя).",
        "Обработка: книгу уже выдали, лимит превышен — бросать исключения.",
        "Написать 5+ юнит-тестов (xUnit/NUnit) на ключевые сценарии.",
        "Все тесты должны проходить.",
    };

    /// <inheritdoc/>
    public void Run()
    {
        var library = new Library();
        var reader = new Reader("Ирина");
        var book = new Book("Капитанская дочка", "А. С. Пушкин");

        library.Borrow(reader, book);
        Console.WriteLine($"{reader.Name} взяла книгу «{book.Title}».");
        Console.WriteLine($"Доступна → {book.IsAvailable}");

        try
        {
            library.Borrow(new Reader("Андрей"), book);
        }
        catch (InvalidOperationException error)
        {
            Console.WriteLine(error.Message);
        }

        library.Return(reader, book);
        Console.WriteLine($"После возврата доступна → {book.IsAvailable}");
        Console.WriteLine($"Осталось у читателя → {reader.BorrowedBooks.Count}");
    }
}
