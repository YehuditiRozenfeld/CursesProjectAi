using System.ComponentModel;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;

var builder = Host.CreateApplicationBuilder(args);

// Stdio transport uses stdout for protocol messages: send all logs to stderr.
builder.Logging.ClearProviders();
builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);

var connectionString =
    Environment.GetEnvironmentVariable("COURSE_DB_CONNECTION")
    ?? "Server=(localdb)\\MSSQLLocalDB;Database=CourseRegistrationDb;Trusted_Connection=True;TrustServerCertificate=True;";

builder.Services.AddSingleton(new CourseStore(connectionString));

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithTools<CourseTools>();

await builder.Build().RunAsync();

// ------------------------------------------------------------------
// Data access (plain ADO.NET - no EF dependency in the MCP server)
// ------------------------------------------------------------------
public class CourseStore
{
    private readonly string _connectionString;

    public CourseStore(string connectionString) => _connectionString = connectionString;

    private SqlConnection Open()
    {
        var connection = new SqlConnection(_connectionString);
        connection.Open();
        return connection;
    }

    public List<CourseRow> ListCourses(string? search)
    {
        var result = new List<CourseRow>();
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT c.Id, c.Name, c.Description, c.TeacherName, c.DayOfWeek, c.StartTime,
                   c.MaxRegistrations, COUNT(r.Id) AS RegisteredCount
            FROM dbo.Courses c
            LEFT JOIN dbo.Registrations r ON r.CourseId = c.Id
            WHERE (@search IS NULL OR c.Name LIKE '%' + @search + '%')
            GROUP BY c.Id, c.Name, c.Description, c.TeacherName, c.DayOfWeek, c.StartTime, c.MaxRegistrations
            ORDER BY c.Id
            """;
        command.Parameters.AddWithValue("@search", string.IsNullOrWhiteSpace(search) ? DBNull.Value : search.Trim());

        using var reader = command.ExecuteReader();
        while (reader.Read()) result.Add(ReadCourse(reader));
        return result;
    }

    public CourseRow? GetCourse(int id)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT c.Id, c.Name, c.Description, c.TeacherName, c.DayOfWeek, c.StartTime,
                   c.MaxRegistrations, COUNT(r.Id) AS RegisteredCount
            FROM dbo.Courses c
            LEFT JOIN dbo.Registrations r ON r.CourseId = c.Id
            WHERE c.Id = @id
            GROUP BY c.Id, c.Name, c.Description, c.TeacherName, c.DayOfWeek, c.StartTime, c.MaxRegistrations
            """;
        command.Parameters.AddWithValue("@id", id);

        using var reader = command.ExecuteReader();
        return reader.Read() ? ReadCourse(reader) : null;
    }

    public List<RegistrationRow> ListRegistrations(int courseId)
    {
        var result = new List<RegistrationRow>();
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, CourseId, FullName, Phone, Note, RegisteredAt
            FROM dbo.Registrations WHERE CourseId = @courseId ORDER BY Id
            """;
        command.Parameters.AddWithValue("@courseId", courseId);

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new RegistrationRow(
                reader.GetInt32(0),
                reader.GetInt32(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.IsDBNull(4) ? null : reader.GetString(4),
                reader.GetDateTime(5)));
        }
        return result;
    }

    public int CreateCourse(string name, string? description, string teacherName, string dayOfWeek, TimeSpan startTime, int maxRegistrations)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO dbo.Courses (Name, Description, TeacherName, DayOfWeek, StartTime, MaxRegistrations)
            OUTPUT INSERTED.Id
            VALUES (@name, @description, @teacherName, @dayOfWeek, @startTime, @maxRegistrations)
            """;
        command.Parameters.AddWithValue("@name", name.Trim());
        command.Parameters.AddWithValue("@description", (object?)description?.Trim() ?? DBNull.Value);
        command.Parameters.AddWithValue("@teacherName", teacherName.Trim());
        command.Parameters.AddWithValue("@dayOfWeek", dayOfWeek.Trim());
        command.Parameters.AddWithValue("@startTime", startTime);
        command.Parameters.AddWithValue("@maxRegistrations", maxRegistrations);
        return (int)command.ExecuteScalar()!;
    }

    public bool UpdateCourse(int id, string name, string? description, string teacherName, string dayOfWeek, TimeSpan startTime, int maxRegistrations)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE dbo.Courses
            SET Name = @name, Description = @description, TeacherName = @teacherName,
                DayOfWeek = @dayOfWeek, StartTime = @startTime, MaxRegistrations = @maxRegistrations
            WHERE Id = @id
            """;
        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@name", name.Trim());
        command.Parameters.AddWithValue("@description", (object?)description?.Trim() ?? DBNull.Value);
        command.Parameters.AddWithValue("@teacherName", teacherName.Trim());
        command.Parameters.AddWithValue("@dayOfWeek", dayOfWeek.Trim());
        command.Parameters.AddWithValue("@startTime", startTime);
        command.Parameters.AddWithValue("@maxRegistrations", maxRegistrations);
        return command.ExecuteNonQuery() > 0;
    }

    public bool DeleteCourse(int id)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM dbo.Courses WHERE Id = @id";
        command.Parameters.AddWithValue("@id", id);
        return command.ExecuteNonQuery() > 0;
    }

    public int CountRegistrations(int courseId)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM dbo.Registrations WHERE CourseId = @courseId";
        command.Parameters.AddWithValue("@courseId", courseId);
        return (int)command.ExecuteScalar()!;
    }

    public int AddRegistration(int courseId, string fullName, string phone, string? note)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO dbo.Registrations (CourseId, FullName, Phone, Note)
            OUTPUT INSERTED.Id
            VALUES (@courseId, @fullName, @phone, @note)
            """;
        command.Parameters.AddWithValue("@courseId", courseId);
        command.Parameters.AddWithValue("@fullName", fullName.Trim());
        command.Parameters.AddWithValue("@phone", phone.Trim());
        command.Parameters.AddWithValue("@note", (object?)note?.Trim() ?? DBNull.Value);
        return (int)command.ExecuteScalar()!;
    }

    public bool DeleteRegistration(int registrationId)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM dbo.Registrations WHERE Id = @id";
        command.Parameters.AddWithValue("@id", registrationId);
        return command.ExecuteNonQuery() > 0;
    }

    public List<RegistrationRow> ListAllRegistrations()
    {
        var result = new List<RegistrationRow>();
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, CourseId, FullName, Phone, Note, RegisteredAt
            FROM dbo.Registrations ORDER BY Id
            """;

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new RegistrationRow(
                reader.GetInt32(0),
                reader.GetInt32(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.IsDBNull(4) ? null : reader.GetString(4),
                reader.GetDateTime(5)));
        }
        return result;
    }

    public RegistrationRow? GetRegistration(int id)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, CourseId, FullName, Phone, Note, RegisteredAt
            FROM dbo.Registrations WHERE Id = @id
            """;
        command.Parameters.AddWithValue("@id", id);

        using var reader = command.ExecuteReader();
        if (!reader.Read()) return null;

        return new RegistrationRow(
            reader.GetInt32(0),
            reader.GetInt32(1),
            reader.GetString(2),
            reader.GetString(3),
            reader.IsDBNull(4) ? null : reader.GetString(4),
            reader.GetDateTime(5));
    }

    public bool UpdateRegistration(int id, string fullName, string phone, string? note)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE dbo.Registrations
            SET FullName = @fullName, Phone = @phone, Note = @note
            WHERE Id = @id
            """;
        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@fullName", fullName.Trim());
        command.Parameters.AddWithValue("@phone", phone.Trim());
        command.Parameters.AddWithValue("@note", (object?)note?.Trim() ?? DBNull.Value);
        return command.ExecuteNonQuery() > 0;
    }

    private static CourseRow ReadCourse(SqlDataReader reader) => new(
        reader.GetInt32(0),
        reader.GetString(1),
        reader.IsDBNull(2) ? null : reader.GetString(2),
        reader.GetString(3),
        reader.GetString(4),
        reader.GetTimeSpan(5).ToString(),
        reader.GetInt32(6),
        reader.GetInt32(7));
}

public record CourseRow(int Id, string Name, string? Description, string TeacherName, string DayOfWeek,
    string StartTime, int MaxRegistrations, int RegisteredCount)
{
    public bool IsFull => RegisteredCount >= MaxRegistrations;
}

public record RegistrationRow(int Id, int CourseId, string FullName, string Phone, string? Note, DateTime RegisteredAt);

// ------------------------------------------------------------------
// MCP tools exposed to AI clients
// ------------------------------------------------------------------
[McpServerToolType]
public class CourseTools
{
    private readonly CourseStore _store;

    public CourseTools(CourseStore store) => _store = store;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        WriteIndented = false
    };

    private static string Json(object value) => JsonSerializer.Serialize(value, JsonOptions);

    [McpServerTool(Name = "list_courses")]
    [Description("מחזיר את כל הקורסים, עם אפשרות סינון לפי שם קורס. כולל מספר נרשמות וסטטוס מלא/פנוי.")]
    public string ListCourses([Description("טקסט לחיפוש בשם הקורס (אופציונלי)")] string? search = null)
        => Json(_store.ListCourses(search));

    [McpServerTool(Name = "get_course")]
    [Description("מחזיר קורס בודד לפי מזהה, כולל רשימת הנרשמות.")]
    public string GetCourse([Description("מזהה הקורס")] int id)
    {
        var course = _store.GetCourse(id);
        if (course is null) return Json(new { error = "הקורס לא נמצא" });

        return Json(new { course, registrations = _store.ListRegistrations(id) });
    }

    [McpServerTool(Name = "create_course")]
    [Description("יוצר קורס חדש.")]
    public string CreateCourse(
        [Description("שם הקורס")] string name,
        [Description("שם המורה")] string teacherName,
        [Description("יום בשבוע")] string dayOfWeek,
        [Description("שעת התחלה (HH:mm)")] string startTime,
        [Description("מספר מקומות מקסימלי")] int maxRegistrations,
        [Description("תיאור (אופציונלי)")] string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(teacherName))
            return Json(new { error = "שם הקורס ושם המורה הם שדות חובה" });
        if (maxRegistrations < 1)
            return Json(new { error = "מספר המקומות חייב להיות גדול מ-0" });
        if (!TimeSpan.TryParse(startTime, out var parsedTime))
            return Json(new { error = "שעת התחלה לא תקינה, יש להזין בפורמט HH:mm" });

        var id = _store.CreateCourse(name, description, teacherName, dayOfWeek, parsedTime, maxRegistrations);
        return Json(new { id, message = "הקורס נוצר בהצלחה" });
    }

    [McpServerTool(Name = "update_course")]
    [Description("מעדכן קורס קיים.")]
    public string UpdateCourse(
        [Description("מזהה הקורס")] int id,
        [Description("שם הקורס")] string name,
        [Description("שם המורה")] string teacherName,
        [Description("יום בשבוע")] string dayOfWeek,
        [Description("שעת התחלה (HH:mm)")] string startTime,
        [Description("מספר מקומות מקסימלי")] int maxRegistrations,
        [Description("תיאור (אופציונלי)")] string? description = null)
    {
        var existing = _store.GetCourse(id);
        if (existing is null) return Json(new { error = "הקורס לא נמצא" });
        if (maxRegistrations < existing.RegisteredCount)
            return Json(new { error = $"לא ניתן להקטין את מספר המקומות מתחת למספר הנרשמות הקיים ({existing.RegisteredCount})" });
        if (!TimeSpan.TryParse(startTime, out var parsedTime))
            return Json(new { error = "שעת התחלה לא תקינה, יש להזין בפורמט HH:mm" });

        _store.UpdateCourse(id, name, description, teacherName, dayOfWeek, parsedTime, maxRegistrations);
        return Json(new { message = "הקורס עודכן בהצלחה" });
    }

    [McpServerTool(Name = "delete_course")]
    [Description("מוחק קורס ואת כל הנרשמות שלו.")]
    public string DeleteCourse([Description("מזהה הקורס")] int id)
        => _store.DeleteCourse(id)
            ? Json(new { message = "הקורס נמחק בהצלחה" })
            : Json(new { error = "הקורס לא נמצא" });

    [McpServerTool(Name = "add_registration")]
    [Description("מוסיף נרשמת לקורס. נכשל אם הקורס מלא.")]
    public string AddRegistration(
        [Description("מזהה הקורס")] int courseId,
        [Description("שם מלא")] string fullName,
        [Description("טלפון")] string phone,
        [Description("הערה (אופציונלי)")] string? note = null)
    {
        var course = _store.GetCourse(courseId);
        if (course is null) return Json(new { error = "הקורס לא נמצא" });
        if (course.IsFull) return Json(new { error = "הקורס מלא - לא ניתן להוסיף נרשמות" });
        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(phone))
            return Json(new { error = "שם מלא וטלפון הם שדות חובה" });

        var id = _store.AddRegistration(courseId, fullName, phone, note);
        return Json(new { id, message = "הנרשמת נוספה בהצלחה" });
    }

    [McpServerTool(Name = "delete_registration")]
    [Description("מוחק נרשמת מקורס.")]
    public string DeleteRegistration([Description("מזהה הנרשמת")] int registrationId)
        => _store.DeleteRegistration(registrationId)
            ? Json(new { message = "הנרשמת נמחקה בהצלחה" })
            : Json(new { error = "הנרשמת לא נמצאה" });

    [McpServerTool(Name = "list_registrations")]
    [Description("מחזיר את כל הנרשמות, עם אפשרות סינון לפי מזהה קורס.")]
    public string ListRegistrations([Description("מזהה קורס לסינון (אופציונלי)")] int? courseId = null)
        => Json(courseId is null
            ? _store.ListAllRegistrations()
            : _store.ListRegistrations(courseId.Value));

    [McpServerTool(Name = "get_registration")]
    [Description("מחזיר נרשמת בודדת לפי מזהה.")]
    public string GetRegistration([Description("מזהה הנרשמת")] int id)
    {
        var registration = _store.GetRegistration(id);
        return registration is null
            ? Json(new { error = "הנרשמת לא נמצאה" })
            : Json(registration);
    }

    [McpServerTool(Name = "update_registration")]
    [Description("מעדכן פרטי נרשמת קיימת.")]
    public string UpdateRegistration(
        [Description("מזהה הנרשמת")] int id,
        [Description("שם מלא")] string fullName,
        [Description("טלפון")] string phone,
        [Description("הערה (אופציונלי)")] string? note = null)
    {
        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(phone))
            return Json(new { error = "שם מלא וטלפון הם שדות חובה" });

        return _store.UpdateRegistration(id, fullName, phone, note)
            ? Json(new { message = "הנרשמת עודכנה בהצלחה" })
            : Json(new { error = "הנרשמת לא נמצאה" });
    }
}
