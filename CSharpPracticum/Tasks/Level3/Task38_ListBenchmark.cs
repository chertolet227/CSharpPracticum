using System.Diagnostics;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 38. List&lt;T&gt; vs LinkedList&lt;T&gt; (бенчмарк).</summary>
public sealed class Task38_ListBenchmark : ITask
{
    /// <inheritdoc/>
    public string Title =>
        "List<T> vs LinkedList<T> (бенчмарк)";

    /// <inheritdoc/>
    public string Description =>
        "сравнить вставку в середину List<T> и LinkedList<T>.";

    /// <inheritdoc/>
    public string Hint =>
        "Сравнивай вставку в одинаковые позиции. Найди начальную середину LinkedList " +
        "заранее и отдельно измерь время поиска.";

    /// <inheritdoc/>
    public string Expected =>
        "времена выведены, есть вывод о разнице (LinkedList быстрее на вставке, но " +
        "медленнее на поиске по индексу).";

    /// <inheritdoc/>
    public string[] Requirements => new[]
    {
        "Создать List<int> и LinkedList<int> по 100 000 элементов.",
        "Вставить 1000 элементов в середину каждой коллекции.",
        "Замерить время через Stopwatch.",
        "Вывести оба времени и объяснить результат в комментарии.",
    };

    /// <inheritdoc/>
    public void Run()
    {
        const int size = 100_000;
        const int repeats = 1_000;
        var list = new List<int>(size + repeats);
        list.AddRange(Enumerable.Range(0, size));
        var linked = new LinkedList<int>(list);

        // Поиск узла требует обхода. Замеряем его отдельно.
        var timer = Stopwatch.StartNew();
        var middle = linked.Find(size / 2)!;
        timer.Stop();
        double searchMs = timer.Elapsed.TotalMilliseconds;

        // Массив внутри List сдвигает элементы справа от вставки.
        timer.Restart();
        for (int i = 1; i <= repeats; i++)
        {
            list.Insert(list.Count / 2, -i);
        }
        timer.Stop();
        double listMs = timer.Elapsed.TotalMilliseconds;

        // У известного узла достаточно изменить соседние ссылки.
        timer.Restart();
        for (int i = 1; i <= repeats; i++)
        {
            var inserted = linked.AddBefore(middle, -i);
            if (linked.Count % 2 == 1)
            {
                middle = inserted;
            }
        }
        timer.Stop();
        double linkedMs = timer.Elapsed.TotalMilliseconds;

        Console.WriteLine($"Поиск узла → {searchMs:F3} мс");
        Console.WriteLine($"List → {listMs:F3} мс");
        Console.WriteLine($"LinkedList → {linkedMs:F3} мс");
        Console.WriteLine($"Размеры → {list.Count} и {linked.Count}");
        Console.WriteLine($"Совпадают → {list.SequenceEqual(linked)}");
        Console.WriteLine("List сдвигает часть массива. У LinkedList");
        Console.WriteLine("вставка быстрая, когда нужный узел уже найден.");
    }
}
