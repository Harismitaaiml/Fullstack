# Part 1: ADO.NET + AngularJS

Part 1 is the **ADO.NET slice** of the one shared Web API (`SchoolPortal.Api`).

| | Where |
|---|---|
| API URLs | `https://localhost:44312/api/ado/courses`, `/api/ado/auth/login`, `/api/ado/auth/register` |
| Data access (ADO.NET) | `SchoolPortal.Api/DataAccess/AdoNet/`: `SqlConnection`, `SqlCommand` + parameters, `SqlDataReader`, `SqlDataAdapter` + `DataSet`, `ExecuteScalar`, stored procedures |
| Database | `SchoolPortalDb`, created by `Database/SchoolPortal.sql` (tables, stored procedures, demo data) |
| Connection string | `SchoolPortal.Api/appsettings.json` → `ConnectionStrings:AdoNet` |
| Frontend (AngularJS) | `SchoolPortal.Api/wwwroot/part1/`, served at `https://localhost:44312/part1/` |
| Frontend tests (Jasmine + Karma) | `frontend-tests/` (21 specs, `$httpBackend` mocks) |
| Backend tests (xUnit + Moq) | `SchoolPortal.Tests/` (shared with Parts 2 and 3) |
| Notes | `docs/Concepts-and-Viva-Notes.md`, `docs/ER-Diagram.md` |

## Steps

1. **Database.** In SSMS (server PSILENL145), open `Database/SchoolPortal.sql` and press F5. Check that `SchoolPortalDb` has `Users`, `Courses` and `Enrollments`.
2. **Run.** Open `SchoolPortal.sln` (repo root), choose **IIS Express**, and press **Ctrl+F5**. Open `https://localhost:44312/part1/` and log in as the Teacher and then the Student.
3. **Backend tests.** `dotnet test SchoolPortal.Tests` from the repo root. The ADO.NET-specific ones are `AdoNet_*` in `SqlExceptionScenarioTests`, and the `ado` cases of `RoleAccessIntegrationTests`.
4. **Frontend tests.**
   ```
   cd Part1-ADO.NET-AngularJS\frontend-tests
   npm install
   npm test
   ```
   Expect `Executed 21 of 21 SUCCESS`. Karma uses Chrome or Edge automatically.
5. **API tests.** Use `SchoolPortal.Api/SchoolPortal.Api.http` with `@approach = ado`, or the Postman folder **Part 1 - ADO.NET**.
6. **Regression demo.** In `SchoolPortal.Api/Controllers/CoursesController.cs`, change `request.Credits > 10` to `> 20`. `dotnet test SchoolPortal.Tests` then fails `Create_InvalidData_ReturnsBadRequest(credits: 11)`. Revert it, and everything passes.

## Requirement → where
| Requirement | Covered by |
|---|---|
| ADO.NET, no ORM, raw SQL / stored procedures | `DataAccess/AdoNet/*Repository.cs` + `Database/SchoolPortal.sql` |
| Connection string from appsettings.json via configuration | `ConnectionStrings:AdoNet` read through `IConfiguration` |
| All DB logic in a DAL / repository | `ICourseRepository` / `IUserRepository` implemented in `AdoNet/` |
| ≥5 xUnit tests, Moq-mocked DAL, valid / edge / SqlException | `CoursesControllerTests`, `SqlExceptionScenarioTests` (a real SqlException) |
| Role-based access tests | `RoleAttributeTests`, `RoleAccessIntegrationTests` (`ado`) |
| Jasmine tests for ≥2 controllers/services, success / failure / role UI | `frontend-tests/specs/*` |
| JWT via HTTP interceptor, role-based UI | `wwwroot/part1/app/services/auth.interceptor.js`, `views/courses.html` (`ng-if="vm.isTeacher"`) |
| IIS Express | `SchoolPortal.Api/Properties/launchSettings.json` |
