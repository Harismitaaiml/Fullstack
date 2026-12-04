/* =====================================================================
   SchoolPortal database script (SQL Server)
   Run this whole file in SSMS (File > Open > this file, then F5).
   It creates the database, tables, stored procedures and demo data.
   Safe to re-run: it drops and recreates everything.
   ===================================================================== */

USE master;
GO

IF DB_ID('SchoolPortalDb') IS NOT NULL
BEGIN
    ALTER DATABASE SchoolPortalDb SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE SchoolPortalDb;
END
GO

CREATE DATABASE SchoolPortalDb;
GO

USE SchoolPortalDb;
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
   STORED PROCEDURES  (called from C# through SqlCommand)
   --------------------------------------------------------------------- */

CREATE PROCEDURE dbo.sp_Users_Create
    @Name NVARCHAR(100), @DateOfBirth DATE, @Designation NVARCHAR(10),
    @Email NVARCHAR(256), @PasswordHash NVARCHAR(256)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Users (Name, DateOfBirth, Designation, Email, PasswordHash)
    VALUES (@Name, @DateOfBirth, @Designation, @Email, @PasswordHash);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS NewId;
END
GO

CREATE PROCEDURE dbo.sp_Users_GetByEmail
    @Email NVARCHAR(256)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT UserId, Name, DateOfBirth, Designation, Email, PasswordHash
    FROM dbo.Users WHERE Email = @Email;
END
GO

CREATE PROCEDURE dbo.sp_Courses_GetAll
AS
BEGIN
    SET NOCOUNT ON;
    SELECT CourseId, Title, Description, Credits, CreatedBy, CreatedAt
    FROM dbo.Courses ORDER BY CourseId;
END
GO

CREATE PROCEDURE dbo.sp_Courses_GetById
    @CourseId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT CourseId, Title, Description, Credits, CreatedBy, CreatedAt
    FROM dbo.Courses WHERE CourseId = @CourseId;
END
GO

CREATE PROCEDURE dbo.sp_Courses_Create
    @Title NVARCHAR(150), @Description NVARCHAR(1000), @Credits INT, @CreatedBy INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Courses (Title, Description, Credits, CreatedBy)
    VALUES (@Title, @Description, @Credits, @CreatedBy);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS NewId;
END
GO

CREATE PROCEDURE dbo.sp_Courses_Update
    @CourseId INT, @Title NVARCHAR(150), @Description NVARCHAR(1000), @Credits INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Courses
    SET Title = @Title, Description = @Description, Credits = @Credits
    WHERE CourseId = @CourseId;
    SELECT @@ROWCOUNT AS RowsAffected;
END
GO

CREATE PROCEDURE dbo.sp_Courses_Delete
    @CourseId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Courses WHERE CourseId = @CourseId;
    SELECT @@ROWCOUNT AS RowsAffected;
END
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
