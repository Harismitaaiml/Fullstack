/* =====================================================================
   SchoolPortal - DATABASE FIRST script (SQL Server)
   STEP 1 of DB First: the database is the source of truth, so we create
   it here in SQL Server BEFORE writing any C#. Then Scaffold-DbContext
   reads these tables and generates the C# model classes + DbContext.
   Run this whole file in SSMS (File > Open > this file, then F5).
   Safe to re-run: it drops and recreates everything.
   ===================================================================== */

USE master;
GO

IF DB_ID('SchoolPortalDbFirstDb') IS NOT NULL
BEGIN
    ALTER DATABASE SchoolPortalDbFirstDb SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE SchoolPortalDbFirstDb;
END
GO

CREATE DATABASE SchoolPortalDbFirstDb;
GO

USE SchoolPortalDbFirstDb;
GO

/* ---------------------------------------------------------------------
   TABLES  (normalized to 3NF)
   Users        - one row per account (Student or Teacher)
   Courses      - records that Teachers manage and Students read
   Enrollments  - which student is in which course (many-to-many link)
   --------------------------------------------------------------------- */

CREATE TABLE dbo.Users
(
    UserId        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    Name          NVARCHAR(100)     NOT NULL,
    DateOfBirth   DATE              NOT NULL,
    Designation   NVARCHAR(10)      NOT NULL
                  CONSTRAINT CK_Users_Designation CHECK (Designation IN ('Student', 'Teacher')),
    Email         NVARCHAR(256)     NOT NULL CONSTRAINT UQ_Users_Email UNIQUE,
    PasswordHash  NVARCHAR(256)     NOT NULL,   -- PBKDF2 hash, never the plain password
    CreatedAt     DATETIME2         NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT SYSUTCDATETIME()
);
GO

CREATE TABLE dbo.Courses
(
    CourseId     INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Courses PRIMARY KEY,
    Title        NVARCHAR(150)     NOT NULL,
    Description  NVARCHAR(1000)    NULL,
    Credits      INT               NOT NULL CONSTRAINT CK_Courses_Credits CHECK (Credits BETWEEN 1 AND 10),
    CreatedBy    INT               NULL CONSTRAINT FK_Courses_Users REFERENCES dbo.Users(UserId),
    CreatedAt    DATETIME2         NOT NULL CONSTRAINT DF_Courses_CreatedAt DEFAULT SYSUTCDATETIME()
);
GO

CREATE TABLE dbo.Enrollments
(
    EnrollmentId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Enrollments PRIMARY KEY,
    UserId       INT NOT NULL CONSTRAINT FK_Enrollments_Users   REFERENCES dbo.Users(UserId),
    CourseId     INT NOT NULL CONSTRAINT FK_Enrollments_Courses REFERENCES dbo.Courses(CourseId) ON DELETE CASCADE,
    EnrolledOn   DATE NOT NULL CONSTRAINT DF_Enrollments_EnrolledOn DEFAULT CAST(SYSUTCDATETIME() AS DATE),
    CONSTRAINT UQ_Enrollments_User_Course UNIQUE (UserId, CourseId)
);
GO

/* ---------------------------------------------------------------------
   DEMO DATA
   teacher@school.com / Teacher@123   (Teacher - full CRUD)
   student@school.com / Student@123   (Student - read only)
   --------------------------------------------------------------------- */

INSERT INTO dbo.Users (Name, DateOfBirth, Designation, Email, PasswordHash) VALUES
('Asha Teacher',  '1985-06-15', 'Teacher', 'teacher@school.com',
 '100000.pRrq3yt63zBrsJGE9HC9uw==.5EBUd4vyRvbCqjBbEQ9dcfjOKcMMBMCE44ACcfnns8M='),
('Ravi Student',  '2004-02-20', 'Student', 'student@school.com',
 '100000.CMgB98Tkzeky//aHA7ugAg==.6qwncSOSDCjrgOuIThG8bpNTiyXpqPb4YsWOvFUfi84=');
GO

INSERT INTO dbo.Courses (Title, Description, Credits, CreatedBy) VALUES
('Database Systems',      'Relational design, normalization and SQL.', 4, 1),
('Web API Development',   'Building RESTful services with ASP.NET Core.', 3, 1),
('Software Testing',      'Unit, integration and regression testing.', 3, 1);
GO

INSERT INTO dbo.Enrollments (UserId, CourseId) VALUES (2, 1), (2, 3);
GO

/* ---------------------------------------------------------------------
   PRACTICE QUERIES (joins and subqueries - concept 7.3)
   Highlight one and press F5 to run it on its own.
   --------------------------------------------------------------------- */

-- INNER JOIN: which student is enrolled in which course
-- SELECT u.Name AS Student, c.Title AS Course, e.EnrolledOn
-- FROM dbo.Enrollments e
-- INNER JOIN dbo.Users   u ON u.UserId   = e.UserId
-- INNER JOIN dbo.Courses c ON c.CourseId = e.CourseId;

-- LEFT JOIN: every course and how many students are enrolled (including 0)
-- SELECT c.Title, COUNT(e.EnrollmentId) AS StudentCount
-- FROM dbo.Courses c
-- LEFT JOIN dbo.Enrollments e ON e.CourseId = c.CourseId
-- GROUP BY c.Title;

-- SUBQUERY: courses that nobody has enrolled in yet
-- SELECT Title FROM dbo.Courses
-- WHERE CourseId NOT IN (SELECT CourseId FROM dbo.Enrollments);
