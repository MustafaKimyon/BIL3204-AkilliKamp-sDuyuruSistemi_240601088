using SmartCampus.Domain.Entities;

namespace SmartCampus.Application.Factories;

public static class AnnouncementFactory
{
    public static Announcement CreateAnnouncement(
        string announcementType,
        string title,
        string content,
        int authorId,
        DateTime date,
        string? location = null)
    {
        return announcementType.ToLowerInvariant() switch
        {
            "exam" => new ExamAnnouncement
            {
                Title = title,
                Content = content,
                AuthorId = authorId,
                CreatedDate = DateTime.Now,
                ExamDate = date
            },
            "event" => new EventAnnouncement
            {
                Title = title,
                Content = content,
                AuthorId = authorId,
                CreatedDate = DateTime.Now,
                EventDate = date,
                Location = location ?? string.Empty
            },
            _ => throw new ArgumentException("Geçersiz duyuru tipi. 'exam' veya 'event' kullanın.", nameof(announcementType))
        };
    }
}
