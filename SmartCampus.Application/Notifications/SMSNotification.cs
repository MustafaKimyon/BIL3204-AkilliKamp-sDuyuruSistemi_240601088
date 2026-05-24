using SmartCampus.Domain.Entities;

namespace SmartCampus.Application.Notifications;

public class SMSNotification : INotification
{
    public void Send(User user, string message)
    {
        Console.WriteLine($"SMS Gönderildi -> Alıcı: {user.Name} - Mesaj: {message}");
    }
}
