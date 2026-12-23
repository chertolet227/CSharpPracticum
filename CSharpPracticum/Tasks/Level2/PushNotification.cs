namespace CSharpPracticum.Tasks.Level2;

/// <summary>Показывает в консоли уведомление Push.</summary>
public sealed class PushNotification : INotification
{
    /// <inheritdoc/>
    public void Send(string message)
    {
        Console.WriteLine($"[Push] {message}");
    }
}
