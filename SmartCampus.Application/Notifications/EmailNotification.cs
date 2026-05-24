using SmartCampus.Domain.Entities;

namespace SmartCampus.Application.Notifications;

public class EmailNotification : INotification
{
    public void Send(User user, string message)
    {
        Console.WriteLine($"Email Gönderildi -> Alıcı: {user.Name} - Mesaj: {message}");
    }
}
