using SmartCampus.Domain.Entities;
using SmartCampus.Domain.Interfaces;
using SmartCampus.Application.Singleton;

namespace SmartCampus.Application.Observers;

public class StudentObserver : IObserver
{
    private readonly Student _student;

    public StudentObserver(Student student)
    {
        _student = student;
    }

    public void Update(string message)
    {
        NotificationCenter.Instance.SendNotification(_student, message);
    }
}
