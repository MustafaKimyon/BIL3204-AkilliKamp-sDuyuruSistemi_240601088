using SmartCampus.Domain.Entities;
using SmartCampus.Application.Factories;

namespace SmartCampus.Application.Singleton;

public sealed class NotificationCenter
{
    private static readonly Lazy<NotificationCenter> _instance =
        new(() => new NotificationCenter(), LazyThreadSafetyMode.ExecutionAndPublication);

    public static NotificationCenter Instance => _instance.Value;

    private NotificationCenter()
    {
    }

    public void SendNotification(User user, string message)
    {
        var notification = NotificationFactory.CreateNotification(user.PreferredNotificationType);
        notification.Send(user, message);
    }
}
