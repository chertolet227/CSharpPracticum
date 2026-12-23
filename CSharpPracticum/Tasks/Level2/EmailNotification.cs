namespace CSharpPracticum.Tasks.Level2;

/// <summary>Показывает в консоли уведомление Email.</summary>
public sealed class EmailNotification : INotification
{
    /// <inheritdoc/>
    public void Send(string message)
    {
        Console.WriteLine($"[Email] {message}");
    }
}
