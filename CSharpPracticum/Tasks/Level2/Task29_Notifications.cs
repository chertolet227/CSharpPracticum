using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 29. Паттерн «Фабрика» (уведомления).</summary>
public sealed class Task29_Notifications : ITask
{
    /// <inheritdoc/>
    public string Title =>
        "Паттерн «Фабрика» (уведомления)";

    /// <inheritdoc/>
    public string Description =>
        "реализовать фабрику уведомлений.";

    /// <inheritdoc/>
    public string Hint =>
        "NotificationType, INotification, NotificationFactory.Create";

    /// <inheritdoc/>
    public string Expected =>
        "фабрика возвращает корректный тип по enum, вызов Send работает для всех " +
        "трёх.";

    /// <inheritdoc/>
    public string[] Requirements => new[]
    {
        "Интерфейс INotification с методом Send(string message).",
        "Реализации: EmailNotification, SmsNotification, PushNotification.",
        "NotificationFactory.Create(NotificationType type) — возвращает нужную " +
        "реализацию.",
        "enum NotificationType { Email, Sms, Push }.",
        "Продемонстрировать создание и отправку через фабрику.",
    };

    /// <inheritdoc/>
    public void Run()
    {
        foreach (var type in Enum.GetValues<NotificationType>())
        {
            INotification notification = NotificationFactory.Create(type);
            notification.Send("Заказ готов");
        }
    }
}
