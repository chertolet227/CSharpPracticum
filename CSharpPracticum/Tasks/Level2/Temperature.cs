namespace CSharpPracticum.Tasks.Level2;

/// <summary>Температура с нижней границей по Цельсию.</summary>
public sealed class Temperature
{
    private double _celsius;

    /// <summary>Значение в градусах Цельсия.</summary>
    public double Celsius
    {
        get => _celsius;
        set
        {
            if (!double.IsFinite(value) || value < -273.15)
            {
                throw new ArgumentOutOfRangeException(nameof(Celsius));
            }
            _celsius = value;
        }
    }

    /// <summary>Текущее значение в градусах Фаренгейта.</summary>
    public double Fahrenheit => Celsius * 9.0 / 5.0 + 32;
}
