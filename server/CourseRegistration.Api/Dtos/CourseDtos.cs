using System.ComponentModel.DataAnnotations;

namespace CourseRegistration.Api.Dtos;

public class CourseListItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string TeacherName { get; set; } = string.Empty;
    public string DayOfWeek { get; set; } = string.Empty;
    public string StartTime { get; set; } = string.Empty;
    public int MaxRegistrations { get; set; }
    public int RegisteredCount { get; set; }
    public bool IsFull { get; set; }
}

public class CourseDetailDto : CourseListItemDto
{
    public List<RegistrationDto> Registrations { get; set; } = new();
}

public class RegistrationDto
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Note { get; set; }
    public DateTime RegisteredAt { get; set; }
}

public class CourseUpsertDto
{
    [Required(ErrorMessage = "שם הקורס הוא שדה חובה")]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Required(ErrorMessage = "שם המורה הוא שדה חובה")]
    [StringLength(200)]
    public string TeacherName { get; set; } = string.Empty;

    [Required(ErrorMessage = "יום הקורס הוא שדה חובה")]
    [StringLength(20)]
    public string DayOfWeek { get; set; } = string.Empty;

    public TimeSpan StartTime { get; set; }

    [Range(1, 1000, ErrorMessage = "מספר המקומות המקסימלי חייב להיות בין 1 ל-1000")]
    public int MaxRegistrations { get; set; }
}

public class RegistrationCreateDto
{
    [Required(ErrorMessage = "שם מלא הוא שדה חובה")]
    [StringLength(200)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "טלפון הוא שדה חובה")]
    [StringLength(50)]
    public string Phone { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Note { get; set; }
}
