using SmartCampus.Domain.Entities;
using SmartCampus.Domain.Interfaces;
using SmartCampus.Application.Singleton;

namespace SmartCampus.Application.Observers;

public class TeacherObserver : IObserver
{
    private readonly Teacher _teacher;

    public TeacherObserver(Teacher teacher)
    {
        _teacher = teacher;
    }

    public void Update(string message)
    {
        NotificationCenter.Instance.SendNotification(_teacher, message);
    }
}
