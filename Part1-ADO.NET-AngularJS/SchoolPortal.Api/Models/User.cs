namespace SchoolPortal.Api.Models;

/// <summary>Model: one row of the Users table.</summary>
public class User
{
    public int UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Designation { get; set; } = string.Empty;   // "Student" or "Teacher"
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
}

public static class Roles
{
    public const string Student = "Student";
    public const string Teacher = "Teacher";

    public static bool IsValid(string? role) => role == Student || role == Teacher;
}
