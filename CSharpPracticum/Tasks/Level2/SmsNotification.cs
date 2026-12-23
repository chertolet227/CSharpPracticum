namespace CSharpPracticum.Tasks.Level2;

/// <summary>Показывает в консоли уведомление SMS.</summary>
public sealed class SmsNotification : INotification
{
    /// <inheritdoc/>
    public void Send(string message)
    {
        Console.WriteLine($"[SMS] {message}");
    }
}
