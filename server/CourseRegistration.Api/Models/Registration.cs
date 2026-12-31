namespace CourseRegistration.Api.Models;

public class Registration
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Note { get; set; }
    public DateTime RegisteredAt { get; set; }

    public Course? Course { get; set; }
}
