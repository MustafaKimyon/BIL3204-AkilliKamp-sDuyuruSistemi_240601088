using SmartCampus.Domain.Entities;

namespace SmartCampus.Presentation.Models.ViewModels;

public class AnnouncementIndexViewModel
{
    public List<Announcement> Announcements { get; set; } = new();
    public bool IsTeacher { get; set; }
    public int? CurrentUserId { get; set; }
    public string? CurrentUserEmail { get; set; }
}
