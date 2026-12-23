namespace CSharpPracticum.Tasks.Level2;

/// <summary>Круг заданного радиуса.</summary>
public sealed class Circle(double radius) : IShape
{
    /// <inheritdoc/>
    public double Area() => Math.PI * radius * radius;

    /// <inheritdoc/>
    public double Perimeter() => 2 * Math.PI * radius;
}
