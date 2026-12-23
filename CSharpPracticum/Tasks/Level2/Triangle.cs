namespace CSharpPracticum.Tasks.Level2;

/// <summary>Треугольник по трём сторонам.</summary>
public sealed class Triangle(double a, double b, double c) : IShape
{
    /// <inheritdoc/>
    public double Area()
    {
        double p = Perimeter() / 2;
        return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
    }

    /// <inheritdoc/>
    public double Perimeter() => a + b + c;
}
