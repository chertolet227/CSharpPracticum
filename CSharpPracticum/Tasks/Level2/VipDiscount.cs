namespace CSharpPracticum.Tasks.Level2;

/// <summary>Скидка 10 процентов.</summary>
public sealed class VipDiscount : IDiscountStrategy
{
    /// <inheritdoc/>
    public decimal Apply(decimal price) => price * 0.90m;
}
