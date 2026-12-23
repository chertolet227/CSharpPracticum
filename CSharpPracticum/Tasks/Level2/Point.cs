namespace CSharpPracticum.Tasks.Level2;

/// <summary>Точка с равенством по двум координатам.</summary>
public sealed class Point(int x, int y) : IEquatable<Point>
{
    /// <summary>Горизонтальная координата.</summary>
    public int X { get; } = x;

    /// <summary>Вертикальная координата.</summary>
    public int Y { get; } = y;

    /// <inheritdoc/>
    public bool Equals(Point? other)
    {
        return other is not null && X == other.X && Y == other.Y;
    }

    /// <inheritdoc/>
    public override bool Equals(object? obj)
    {
        return obj is Point other && Equals(other);
    }

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(X, Y);
}
