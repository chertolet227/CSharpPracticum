namespace CSharpPracticum.Tasks.Level2;

/// <summary>Очередь на кольцевом массиве.</summary>
public sealed class MyQueue<T>
{
    private T[] _items = new T[2];
    private int _head;

    /// <summary>Число элементов в очереди.</summary>
    public int Count { get; private set; }

    /// <summary>Показывает, пуста ли очередь.</summary>
    public bool IsEmpty => Count == 0;

    /// <summary>Добавляет элемент в конец очереди.</summary>
    public void Enqueue(T value)
    {
        if (Count == _items.Length)
        {
            Grow();
        }
        int tail = (_head + Count) % _items.Length;
        _items[tail] = value;
        Count++;
    }

    private void Grow()
    {
        var bigger = new T[_items.Length * 2];
        for (int i = 0; i < Count; i++)
        {
            bigger[i] = _items[(_head + i) % _items.Length];
        }
        _items = bigger;
        _head = 0;
    }

    /// <summary>Читает начало очереди без удаления.</summary>
    public T Peek()
    {
        if (IsEmpty)
        {
            throw new InvalidOperationException("Очередь пуста");
        }
        return _items[_head];
    }

    /// <summary>Возвращает и удаляет первый элемент.</summary>
    public T Dequeue()
    {
        T value = Peek();
        _items[_head] = default!;
        _head = (_head + 1) % _items.Length;
        Count--;
        return value;
    }
}
