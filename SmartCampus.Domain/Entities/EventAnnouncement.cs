namespace SmartCampus.Domain.Entities;

public class EventAnnouncement : Announcement
{
    public DateTime EventDate { get; set; }
    public string Location { get; set; } = string.Empty;
}
