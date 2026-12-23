namespace CSharpPracticum.Tasks.Level2;

/// <summary>Прямоугольник с двумя заданными сторонами.</summary>
public sealed class Rectangle(double width, double height) : IShape
{
    /// <inheritdoc/>
    public double Area() => width * height;

    /// <inheritdoc/>
    public double Perimeter() => 2 * (width + height);
}
