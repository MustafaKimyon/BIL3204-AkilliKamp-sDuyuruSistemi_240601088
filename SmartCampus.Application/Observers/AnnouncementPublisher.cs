using SmartCampus.Domain.Entities;
using SmartCampus.Domain.Interfaces;

namespace SmartCampus.Application.Observers;

public class AnnouncementPublisher : ISubject
{
    private readonly List<IObserver> _observers = new();
    private string _lastMessage = string.Empty;

    public void Attach(IObserver observer)
    {
        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
        }
    }

    public void Detach(IObserver observer)
    {
        _observers.Remove(observer);
    }

    public void Notify()
    {
        foreach (var observer in _observers)
        {
            observer.Update(_lastMessage);
        }
    }

    public void AddAnnouncement(Announcement announcement)
    {
        _lastMessage = $"{announcement.Title}: {announcement.Content}";
        Notify();
    }
}
