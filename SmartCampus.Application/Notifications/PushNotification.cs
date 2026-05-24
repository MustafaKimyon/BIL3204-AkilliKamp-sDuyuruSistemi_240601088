using SmartCampus.Domain.Entities;

namespace SmartCampus.Application.Notifications;

public class PushNotification : INotification
{
    public void Send(User user, string message)
    {
        Console.WriteLine($"Push Gönderildi -> Alıcı: {user.Name} - Mesaj: {message}");
    }
}
