namespace SchoolPortalDbFirst.Api.Models;

public static class Roles
{
    public const string Student = "Student";
    public const string Teacher = "Teacher";

    public static bool IsValid(string? role) => role == Student || role == Teacher;
}
