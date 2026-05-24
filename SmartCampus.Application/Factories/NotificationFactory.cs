using SmartCampus.Domain.Enums;
using SmartCampus.Application.Notifications;

namespace SmartCampus.Application.Factories;

public static class NotificationFactory
{
    public static INotification CreateNotification(NotificationType type)
    {
        return type switch
        {
            NotificationType.Email => new EmailNotification(),
            NotificationType.SMS => new SMSNotification(),
            NotificationType.Push => new PushNotification(),
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Geçersiz bildirim tipi.")
        };
    }
}
