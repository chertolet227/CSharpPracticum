using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 19. Свой стек/очередь на массиве.</summary>
public sealed class Task19_StackAndQueue : ITask
{
    /// <inheritdoc/>
    public string Title =>
        "Свой стек/очередь на массиве";

    /// <inheritdoc/>
    public string Description =>
        "реализовать MyStack<T> и MyQueue<T> на массиве.";

    /// <inheritdoc/>
    public string Hint =>
        "T[], Array.Resize, Count, InvalidOperationException";

    /// <inheritdoc/>
    public string Expected =>
        "оба класса работают на сценарии из 5+ операций, пустая коллекция " +
        "обрабатывается.";

    /// <inheritdoc/>
    public string[] Requirements => new[]
    {
        "Стек: Push, Pop, Peek, Count, IsEmpty.",
        "Очередь: Enqueue, Dequeue, Peek, Count, IsEmpty.",
        "При переполнении — расширять внутренний массив (удвоение).",
        "Pop/Dequeue на пустой коллекции — бросать InvalidOperationException.",
    };

    /// <inheritdoc/>
    public void Run()
    {
        var stack = new MyStack<int>();
        var queue = new MyQueue<int>();

        foreach (int number in new[] { 10, 20, 30 })
        {
            stack.Push(number);
            queue.Enqueue(number);
        }
        Console.WriteLine($"Вершина = {stack.Peek()}, первый = {queue.Peek()}");
        Console.WriteLine($"Размеры = {stack.Count} и {queue.Count}");
        while (!stack.IsEmpty && !queue.IsEmpty)
        {
            Console.WriteLine($"Стек {stack.Pop()}, очередь {queue.Dequeue()}");
        }

        try
        {
            stack.Pop();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine(ex.Message);
        }

        try
        {
            queue.Dequeue();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
