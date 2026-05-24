using SmartCampus.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using SmartCampus.Infrastructure.Data;

namespace SmartCampus.Infrastructure.Repositories;

public class AnnouncementRepository : IAnnouncementRepository
{
    private readonly SmartCampusDbContext _context;

    public AnnouncementRepository(SmartCampusDbContext context)
    {
        _context = context;
    }

    public void Add(Announcement announcement)
    {
        _context.Announcements.Add(announcement);
        _context.SaveChanges();
    }

    public List<Announcement> GetAll()
    {
        return _context.Announcements
            .Include(a => a.Author)
            .ToList();
    }

    public void Update(Announcement announcement)
    {
        _context.Announcements.Update(announcement);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var announcement = _context.Announcements.First(a => a.Id == id);
        _context.Announcements.Remove(announcement);
        _context.SaveChanges();
    }
}
