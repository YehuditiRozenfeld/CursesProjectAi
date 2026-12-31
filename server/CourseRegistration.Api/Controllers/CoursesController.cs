using CourseRegistration.Api.Data;
using CourseRegistration.Api.Dtos;
using CourseRegistration.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseRegistration.Api.Controllers;

[ApiController]
[Route("api/courses")]
public class CoursesController : ControllerBase
{
    private readonly AppDbContext _db;

    public CoursesController(AppDbContext db) => _db = db;

    // GET api/courses?search=...
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CourseListItemDto>>> GetAll([FromQuery] string? search)
    {
        var query = _db.Courses.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(c => c.Name.Contains(term));
        }

        var courses = await query
            .OrderBy(c => c.Id)
            .Select(c => new CourseListItemDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                TeacherName = c.TeacherName,
                DayOfWeek = c.DayOfWeek,
                StartTime = c.StartTime.ToString(),
                MaxRegistrations = c.MaxRegistrations,
                RegisteredCount = c.Registrations.Count
            })
            .ToListAsync();

        foreach (var course in courses)
        {
            course.IsFull = course.RegisteredCount >= course.MaxRegistrations;
        }

        return Ok(courses);
    }

    // GET api/courses/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CourseDetailDto>> GetById(int id)
    {
        var course = await _db.Courses.AsNoTracking()
            .Include(c => c.Registrations)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course is null) return NotFound(new { message = "הקורס לא נמצא" });

        return Ok(ToDetail(course));
    }

    // POST api/courses
    [HttpPost]
    public async Task<ActionResult<CourseDetailDto>> Create(CourseUpsertDto dto)
    {
        var course = new Course
        {
            Name = dto.Name.Trim(),
            Description = dto.Description?.Trim(),
            TeacherName = dto.TeacherName.Trim(),
            DayOfWeek = dto.DayOfWeek.Trim(),
            StartTime = dto.StartTime,
            MaxRegistrations = dto.MaxRegistrations
        };

        _db.Courses.Add(course);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = course.Id }, ToDetail(course));
    }

    // PUT api/courses/5
    [HttpPut("{id:int}")]
    public async Task<ActionResult<CourseDetailDto>> Update(int id, CourseUpsertDto dto)
    {
        var course = await _db.Courses
            .Include(c => c.Registrations)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course is null) return NotFound(new { message = "הקורס לא נמצא" });

        if (dto.MaxRegistrations < course.Registrations.Count)
        {
            return BadRequest(new
            {
                message = $"לא ניתן להקטין את מספר המקומות מתחת למספר הנרשמות הקיים ({course.Registrations.Count})"
            });
        }

        course.Name = dto.Name.Trim();
        course.Description = dto.Description?.Trim();
        course.TeacherName = dto.TeacherName.Trim();
        course.DayOfWeek = dto.DayOfWeek.Trim();
        course.StartTime = dto.StartTime;
        course.MaxRegistrations = dto.MaxRegistrations;

        await _db.SaveChangesAsync();

        return Ok(ToDetail(course));
    }

    // DELETE api/courses/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var course = await _db.Courses.FindAsync(id);
        if (course is null) return NotFound(new { message = "הקורס לא נמצא" });

        _db.Courses.Remove(course);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    // POST api/courses/5/registrations
    [HttpPost("{id:int}/registrations")]
    public async Task<ActionResult<RegistrationDto>> AddRegistration(int id, RegistrationCreateDto dto)
    {
        var course = await _db.Courses
            .Include(c => c.Registrations)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course is null) return NotFound(new { message = "הקורס לא נמצא" });

        if (course.Registrations.Count >= course.MaxRegistrations)
        {
            return Conflict(new { message = "הקורס מלא - לא ניתן להוסיף נרשמות" });
        }

        var registration = new Registration
        {
            CourseId = id,
            FullName = dto.FullName.Trim(),
            Phone = dto.Phone.Trim(),
            Note = dto.Note?.Trim()
        };

        _db.Registrations.Add(registration);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id }, new RegistrationDto
        {
            Id = registration.Id,
            CourseId = registration.CourseId,
            FullName = registration.FullName,
            Phone = registration.Phone,
            Note = registration.Note,
            RegisteredAt = registration.RegisteredAt
        });
    }

    // DELETE api/courses/registrations/7
    [HttpDelete("registrations/{registrationId:int}")]
    public async Task<IActionResult> DeleteRegistration(int registrationId)
    {
        var registration = await _db.Registrations.FindAsync(registrationId);
        if (registration is null) return NotFound(new { message = "הנרשמת לא נמצאה" });

        _db.Registrations.Remove(registration);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    private static CourseDetailDto ToDetail(Course course) => new()
    {
        Id = course.Id,
        Name = course.Name,
        Description = course.Description,
        TeacherName = course.TeacherName,
        DayOfWeek = course.DayOfWeek,
        StartTime = course.StartTime.ToString(),
        MaxRegistrations = course.MaxRegistrations,
        RegisteredCount = course.Registrations.Count,
        IsFull = course.Registrations.Count >= course.MaxRegistrations,
        Registrations = course.Registrations
            .OrderBy(r => r.Id)
            .Select(r => new RegistrationDto
            {
                Id = r.Id,
                CourseId = r.CourseId,
                FullName = r.FullName,
                Phone = r.Phone,
                Note = r.Note,
                RegisteredAt = r.RegisteredAt
            })
            .ToList()
    };
}
