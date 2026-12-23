namespace CSharpPracticum.Tasks.Level2;

/// <summary>Правило вычисления цены после скидки.</summary>
public interface IDiscountStrategy
{
    /// <summary>Вычисляет сумму к оплате.</summary>
    decimal Apply(decimal price);
}
