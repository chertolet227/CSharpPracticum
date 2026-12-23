namespace CSharpPracticum.Tasks.Level2;

/// <summary>Указывает на нехватку средств на счёте.</summary>
public sealed class InsufficientFundsException : Exception
{
    /// <summary>Сохраняет описание ошибки.</summary>
    public InsufficientFundsException(string message) : base(message) { }
}
