namespace CSharpPracticum.Tasks.Level2;

/// <summary>Скидка 20 процентов.</summary>
public sealed class PromoDiscount : IDiscountStrategy
{
    /// <inheritdoc/>
    public decimal Apply(decimal price) => price * 0.80m;
}
