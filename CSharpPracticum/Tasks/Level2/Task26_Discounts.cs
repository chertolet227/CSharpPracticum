using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 26. Паттерн «Стратегия» (скидки).</summary>
public sealed class Task26_Discounts : ITask
{
    /// <inheritdoc/>
    public string Title =>
        "Паттерн «Стратегия» (скидки)";

    /// <inheritdoc/>
    public string Description =>
        "реализовать калькулятор скидок через паттерн «Стратегия».";

    /// <inheritdoc/>
    public string Hint =>
        "IDiscountStrategy, Apply, PriceCalculator, decimal";

    /// <inheritdoc/>
    public string Expected =>
        "цена корректно пересчитывается для всех трёх стратегий без изменения " +
        "PriceCalculator.";

    /// <inheritdoc/>
    public string[] Requirements => new[]
    {
        "Интерфейс IDiscountStrategy с методом Apply(decimal price).",
        "Реализации: NoDiscount, VipDiscount (10%), PromoDiscount (20%).",
        "Класс PriceCalculator, принимающий стратегию в конструкторе.",
        "Продемонстрировать расчёт цены с каждой стратегией.",
    };

    /// <inheritdoc/>
    public void Run()
    {
        IDiscountStrategy[] rules =
        {
            new NoDiscount(), new VipDiscount(), new PromoDiscount()
        };
        foreach (IDiscountStrategy rule in rules)
        {
            var calculator = new PriceCalculator(rule);
            decimal result = calculator.Calculate(1000m);
            Console.WriteLine($"{rule.GetType().Name} = {result:F2}");
        }
    }
}
