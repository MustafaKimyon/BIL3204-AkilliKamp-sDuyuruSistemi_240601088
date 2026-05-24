using SmartCampus.Domain.Entities;

namespace SmartCampus.Infrastructure.Repositories;

public interface IAnnouncementRepository
{
    void Add(Announcement announcement);
    List<Announcement> GetAll();
    void Update(Announcement announcement);
    void Delete(int id);
}
