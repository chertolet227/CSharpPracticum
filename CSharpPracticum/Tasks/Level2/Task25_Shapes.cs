using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 25. Интерфейс IShape + сортировка фигур.</summary>
public sealed class Task25_Shapes : ITask
{
    /// <inheritdoc/>
    public string Title =>
        "Интерфейс IShape + сортировка фигур";

    /// <inheritdoc/>
    public string Description =>
        "реализовать интерфейс фигур и отсортировать их.";

    /// <inheritdoc/>
    public string Hint =>
        "IShape, Math.PI, Math.Sqrt, OrderBy";

    /// <inheritdoc/>
    public string Expected =>
        "площади считаются верно, сортировка по возрастанию площади работает.";

    /// <inheritdoc/>
    public string[] Requirements => new[]
    {
        "IShape с методами Area() и Perimeter().",
        "Классы Circle, Rectangle, Triangle — реализуют IShape.",
        "Создать List<IShape> из 5+ фигур.",
        "Отсортировать по площади (через List.Sort с лямбдой или OrderBy).",
        "Вывести фигуры с площадями до и после сортировки.",
    };

    /// <inheritdoc/>
    public void Run()
    {
        var shapes = new List<IShape>
        {
            new Circle(2), new Rectangle(2, 5), new Triangle(3, 4, 5),
            new Rectangle(2, 2), new Circle(1)
        };
        Console.WriteLine("До сортировки");
        Print(shapes);
        Console.WriteLine("После сортировки");
        Print(shapes.OrderBy(shape => shape.Area()));
    }

    private static void Print(IEnumerable<IShape> shapes)
    {
        foreach (IShape shape in shapes)
        {
            Console.WriteLine($"{shape.GetType().Name} " +
                $"S = {shape.Area():F2}, P = {shape.Perimeter():F2}");
        }
    }
}
