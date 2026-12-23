namespace CSharpPracticum.Tasks.Level2;

/// <summary>Создаёт объект для нужного канала.</summary>
public static class NotificationFactory
{
    /// <summary>Выбирает реализацию по типу уведомления.</summary>
    public static INotification Create(NotificationType type)
    {
        return type switch
        {
            NotificationType.Email => new EmailNotification(),
            NotificationType.Sms => new SmsNotification(),
            NotificationType.Push => new PushNotification(),
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };
    }
}
