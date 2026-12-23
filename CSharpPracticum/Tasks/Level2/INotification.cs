namespace CSharpPracticum.Tasks.Level2;

/// <summary>Общий способ отправки уведомления.</summary>
public interface INotification
{
    /// <summary>Передаёт текст по выбранному каналу.</summary>
    void Send(string message);
}
