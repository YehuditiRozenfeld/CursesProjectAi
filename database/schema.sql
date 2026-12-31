-- ============================================================
--  Course Registration System - Database Schema (SQL Server)
-- ============================================================

IF DB_ID(N'CourseRegistrationDb') IS NULL
BEGIN
    CREATE DATABASE CourseRegistrationDb;
END
GO

USE CourseRegistrationDb;
GO

IF OBJECT_ID(N'dbo.Registrations', N'U') IS NOT NULL DROP TABLE dbo.Registrations;
IF OBJECT_ID(N'dbo.Courses', N'U') IS NOT NULL DROP TABLE dbo.Courses;
GO

CREATE TABLE dbo.Courses
(
    Id               INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Name             NVARCHAR(200) NOT NULL,
    Description      NVARCHAR(1000) NULL,
    TeacherName      NVARCHAR(200) NOT NULL,
    DayOfWeek        NVARCHAR(20)  NOT NULL,
    StartTime        TIME(0)       NOT NULL,
    MaxRegistrations INT           NOT NULL,
    CreatedAt        DATETIME2(0)  NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT CK_Courses_MaxRegistrations CHECK (MaxRegistrations > 0)
);
GO

CREATE TABLE dbo.Registrations
(
    Id           INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    CourseId     INT           NOT NULL,
    FullName     NVARCHAR(200) NOT NULL,
    Phone        NVARCHAR(50)  NOT NULL,
    Note         NVARCHAR(500) NULL,
    RegisteredAt DATETIME2(0)  NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Registrations_Courses FOREIGN KEY (CourseId)
        REFERENCES dbo.Courses (Id) ON DELETE CASCADE
);
GO

CREATE INDEX IX_Registrations_CourseId ON dbo.Registrations (CourseId);
GO
