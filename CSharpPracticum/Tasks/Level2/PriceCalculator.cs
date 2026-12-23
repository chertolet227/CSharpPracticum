namespace CSharpPracticum.Tasks.Level2;

/// <summary>Рассчитывает цену по выбранному правилу.</summary>
public sealed class PriceCalculator
{
    private readonly IDiscountStrategy _strategy;

    /// <summary>Сохраняет правило скидки.</summary>
    public PriceCalculator(IDiscountStrategy strategy)
    {
        _strategy = strategy;
    }

    /// <summary>Проверяет цену и применяет правило.</summary>
    public decimal Calculate(decimal price)
    {
        if (price < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price));
        }
        return _strategy.Apply(price);
    }
}
