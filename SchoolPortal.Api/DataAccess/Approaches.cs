namespace SchoolPortal.Api.DataAccess;

/// <summary>
/// The three data-access approaches hosted by this ONE API. Each key selects a
/// repository implementation (registered as a keyed service in Program.cs) and
/// forms part of the URL: /api/{key}/courses and /api/{key}/auth.
/// </summary>
public static class Approaches
{
    public const string AdoNet = "ado";          // Part 1: ADO.NET + stored procedures -> SchoolPortalDb
    public const string CodeFirst = "codefirst"; // Part 2: EF Core Code First         -> SchoolPortalEfDb
    public const string DbFirst = "dbfirst";     // Part 3: EF Core Database First     -> SchoolPortalDbFirstDb

    public static readonly string[] All = { AdoNet, CodeFirst, DbFirst };
}
