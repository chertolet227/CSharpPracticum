namespace CSharpPracticum.Tasks.Level2;

/// <summary>Стек с растущим массивом.</summary>
public sealed class MyStack<T>
{
    private T[] _items = new T[2];

    /// <summary>Число элементов в стеке.</summary>
    public int Count { get; private set; }

    /// <summary>Показывает, пуст ли стек.</summary>
    public bool IsEmpty => Count == 0;

    /// <summary>Добавляет элемент на вершину.</summary>
    public void Push(T value)
    {
        if (Count == _items.Length)
        {
            Array.Resize(ref _items, _items.Length * 2);
        }
        _items[Count] = value;
        Count++;
    }

    /// <summary>Читает вершину без удаления.</summary>
    public T Peek()
    {
        if (IsEmpty)
        {
            throw new InvalidOperationException("Стек пуст");
        }
        return _items[Count - 1];
    }

    /// <summary>Возвращает и удаляет вершину.</summary>
    public T Pop()
    {
        T value = Peek();
        Count--;
        _items[Count] = default!;
        return value;
    }
}
