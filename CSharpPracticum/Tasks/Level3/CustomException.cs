namespace CSharpPracticum.Tasks.Level3;

/// <summary>Сигнализирует о нарушении правила задания 43.</summary>
public sealed class CustomException : Exception
{
    /// <summary>Передаёт объяснение ошибки базовому классу.</summary>
    public CustomException(string message) : base(message)
    {
    }
}
