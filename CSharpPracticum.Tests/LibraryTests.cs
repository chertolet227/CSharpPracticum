using System;
using System.Collections.Generic;
using System.Text;
using CSharpPracticum.Tasks.Level3;
using Xunit;

namespace CSharpPracticum.Tests;

/// <summary>Проверяет правила выдачи и возврата книг.</summary>
public sealed class LibraryTests
{
    private readonly Library _library = new();
    private readonly Reader _reader = new("Ирина");
    private readonly Book _book = new("Капитанская дочка", "А. С. Пушкин");

    /// <summary>Выданная книга появляется у читателя.</summary>
    [Fact]
    public void BorrowAddsBook()
    {
        _library.Borrow(_reader, _book);

        Assert.False(_book.IsAvailable);
        Assert.Same(_book, Assert.Single(_reader.BorrowedBooks));
    }

    /// <summary>Возврат освобождает книгу и очищает список.</summary>
    [Fact]
    public void ReturnReleasesBook()
    {
        _library.Borrow(_reader, _book);
        _library.Return(_reader, _book);

        Assert.True(_book.IsAvailable);
        Assert.Empty(_reader.BorrowedBooks);
    }

    /// <summary>Другой читатель не может взять занятую книгу.</summary>
    [Fact]
    public void CannotBorrowTwice()
    {
        var other = new Reader("Андрей");
        _library.Borrow(_reader, _book);

        Assert.Throws<InvalidOperationException>(
            () => _library.Borrow(other, _book));

        Assert.Empty(other.BorrowedBooks);
        Assert.Same(_book, Assert.Single(_reader.BorrowedBooks));
        Assert.False(_book.IsAvailable);
    }

    /// <summary>Ровно три книги разрешены.</summary>
    [Fact]
    public void ThirdBookIsAllowed()
    {
        BorrowThree();

        Assert.Equal(3, _reader.BorrowedBooks.Count);
    }

    /// <summary>При превышении лимита книга остаётся свободной.</summary>
    [Fact]
    public void FourthBookIsRejected()
    {
        BorrowThree();
        var fourth = new Book("Дубровский", "А. С. Пушкин");

        Assert.Throws<InvalidOperationException>(
            () => _library.Borrow(_reader, fourth));

        Assert.True(fourth.IsAvailable);
        Assert.Equal(3, _reader.BorrowedBooks.Count);
    }

    /// <summary>Чужой возврат не меняет состояние книги.</summary>
    [Fact]
    public void WrongReaderCannotReturn()
    {
        var other = new Reader("Андрей");
        _library.Borrow(_reader, _book);

        Assert.Throws<InvalidOperationException>(
            () => _library.Return(other, _book));

        Assert.False(_book.IsAvailable);
        Assert.Same(_book, Assert.Single(_reader.BorrowedBooks));
    }

    /// <summary>После возврата книгу можно выдать снова.</summary>
    [Fact]
    public void CanBorrowAfterReturn()
    {
        var other = new Reader("Андрей");
        _library.Borrow(_reader, _book);
        _library.Return(_reader, _book);
        _library.Borrow(other, _book);

        Assert.Same(_book, Assert.Single(other.BorrowedBooks));
        Assert.Empty(_reader.BorrowedBooks);
        Assert.False(_book.IsAvailable);
    }

    private void BorrowThree()
    {
        _library.Borrow(_reader, _book);
        _library.Borrow(_reader, new Book("Мцыри", "М. Ю. Лермонтов"));
        _library.Borrow(_reader, new Book("Ревизор", "Н. В. Гоголь"));
    }
}
