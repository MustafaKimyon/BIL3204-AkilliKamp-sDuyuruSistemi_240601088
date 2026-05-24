namespace SmartCampus.Domain.Entities;

public class Teacher : User
{
    public string Department { get; set; } = string.Empty;
}
