namespace CSharpPracticum.Tasks.Level2;

/// <summary>Полная цена.</summary>
public sealed class NoDiscount : IDiscountStrategy
{
    /// <inheritdoc/>
    public decimal Apply(decimal price) => price;
}
