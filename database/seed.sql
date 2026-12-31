-- ============================================================
--  Sample data (placeholders only - replace with real content)
-- ============================================================

USE CourseRegistrationDb;
GO

DELETE FROM dbo.Registrations;
DELETE FROM dbo.Courses;
DBCC CHECKIDENT ('dbo.Courses', RESEED, 0);
DBCC CHECKIDENT ('dbo.Registrations', RESEED, 0);
GO

INSERT INTO dbo.Courses (Name, Description, TeacherName, DayOfWeek, StartTime, MaxRegistrations)
VALUES
    (N'קורס 1', N'טקסט לדוגמה', N'שם מלא 1', N'יום 1', '09:00', 2),
    (N'קורס 2', N'טקסט לדוגמה', N'שם מלא 2', N'יום 2', '10:30', 3),
    (N'קורס 3', N'טקסט לדוגמה', N'שם מלא 3', N'יום 3', '12:00', 1),
    (N'קורס 4', N'טקסט לדוגמה', N'שם מלא 4', N'יום 4', '14:00', 5),
    (N'קורס 5', N'טקסט לדוגמה', N'שם מלא 5', N'יום 5', '16:00', 2);
GO

-- Course 1 is full (2 of 2), course 3 is full (1 of 1)
INSERT INTO dbo.Registrations (CourseId, FullName, Phone, Note)
VALUES
    (1, N'שם מלא 11', N'050-0000001', N'טקסט לדוגמה'),
    (1, N'שם מלא 12', N'050-0000002', N'טקסט לדוגמה'),
    (2, N'שם מלא 21', N'050-0000003', N'טקסט לדוגמה'),
    (3, N'שם מלא 31', N'050-0000004', N'טקסט לדוגמה'),
    (4, N'שם מלא 41', N'050-0000005', N'טקסט לדוגמה');
GO
