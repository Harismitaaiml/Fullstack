# Part 2: EF Core Code First + React

Part 2 is the **EF Core Code First slice** of the one shared Web API (`SchoolPortal.Api`).

| | Where |
|---|---|
| API URLs | `https://localhost:44312/api/codefirst/courses`, `/api/codefirst/auth/...` |
| Model classes (Data Annotations) | `SchoolPortal.Api/DataAccess/CodeFirst/Entities/` (`User`, `Course`, `Enrollment`) |
| DbContext (Fluent API + seed data) | `SchoolPortal.Api/DataAccess/CodeFirst/AppDbContext.cs` |
| Migrations | `SchoolPortal.Api/DataAccess/CodeFirst/Migrations/` (`InitialCreate`) |
| Repositories (LINQ) | `SchoolPortal.Api/DataAccess/CodeFirst/*Repository.cs` |
| Database | `SchoolPortalEfDb` (created by the migration) |
| Connection string | `appsettings.json` → `ConnectionStrings:CodeFirst` |
| Frontend (React + Axios) | `schoolportal-react/` (source + Jest tests). Built into `SchoolPortal.Api/wwwroot/part2`, served at `/part2/` |
| Selenium tests | `SchoolPortal.Selenium/` (repo root) |
| Notes | `docs/Concepts-and-Viva-Notes.md`, `docs/ER-Diagram.md` |

## EF commands (Package Manager Console, Default project = SchoolPortal.Api)

The one API contains **two** DbContexts (Code First and Database First), so always add **`-Context AppDbContext`**:

```
Add-Migration <Name> -Context AppDbContext -OutputDir DataAccess/CodeFirst/Migrations
Update-Database -Context AppDbContext
Remove-Migration -Context AppDbContext
```

## Steps

1. **Database.** Run `Update-Database -Context AppDbContext`. If `SchoolPortalEfDb` already exists from before, it says there's nothing to apply.
2. **React build.**
   ```
   cd Part2-EF-CodeFirst-React\schoolportal-react
   npm install
   npm run build
   ```
3. **Run.** Open `SchoolPortal.sln`, choose **IIS Express**, press **Ctrl+F5**, and open `https://localhost:44312/part2/`.
4. **Tests.**
   - xUnit: `dotnet test SchoolPortal.Tests` (repo root). See `CodeFirst_*` and the `codefirst` cases, and the `EfRepositoryTests` with InMemory.
   - Jest: `npm test` in `schoolportal-react` (19 tests)
   - Selenium (app running): `dotnet test SchoolPortal.Selenium` (7 tests, against `/part2/`)
5. **Remove-Migration demo.** Add `public string? Room { get; set; }` under `Credits` in `Entities/Course.cs`. Run `Add-Migration AddRoom -Context AppDbContext -OutputDir DataAccess/CodeFirst/Migrations`, then `Remove-Migration -Context AppDbContext`. Then delete the line again.

## Requirement → where
| Requirement | Covered by |
|---|---|
| Model classes with Data Annotations | `Entities/*.cs` |
| DbContext with relationships, constraints, seed data | `AppDbContext.OnModelCreating` (Fluent API + `HasData`) |
| Add-Migration / Update-Database / Remove-Migration | `Migrations/` + the commands above |
| ≥5 xUnit tests, mocked repository | `SchoolPortal.Tests` |
| Jest for ≥2 components/services | `schoolportal-react/src/__tests__/` |
| Selenium: register/login, Teacher CRUD, Student read-only, logout | `SchoolPortal.Selenium/SchoolPortalE2ETests.cs` |
| Axios with JWT interceptor, role-based UI | `src/api/client.js`, `src/components/CoursesPage.jsx` |
