using SmartCampus.Domain.Enums;

namespace SmartCampus.Domain.Entities;

public abstract class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public Role Role { get; set; }
    public NotificationType PreferredNotificationType { get; set; }
}
