using SmartCampus.Domain.Entities;

namespace SmartCampus.Application.Notifications;

public interface INotification
{
    void Send(User user, string message);
}
