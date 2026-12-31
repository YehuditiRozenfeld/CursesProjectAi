namespace CourseRegistration.Api.Models;

public class Course
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string TeacherName { get; set; } = string.Empty;
    public string DayOfWeek { get; set; } = string.Empty;
    public TimeSpan StartTime { get; set; }
    public int MaxRegistrations { get; set; }
    public DateTime CreatedAt { get; set; }

    public List<Registration> Registrations { get; set; } = new();
}
