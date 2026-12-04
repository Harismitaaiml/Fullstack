# Concepts and Viva Notes (Section 7)

Short explanations tied to **this** project. Each one tells you where to point in the code.

> **One shared API:** all three parts run on the same Web API project (`SchoolPortal.Api`). Part 1's code is the **ADO.NET** slice: URLs under `/api/ado`, repositories in `SchoolPortal.Api/DataAccess/AdoNet/`, frontend in `SchoolPortal.Api/wwwroot/part1/`.

## 7.1 MVC / Web API architecture
- **Model**: classes that represent data. Here: `Models/User.cs`, `Models/Course.cs` and the DTOs in `Models/Dtos.cs`.
- **View**: what the user sees. In a Web API the server returns JSON, and the "view" is the AngularJS app (`wwwroot/views/*.html`).
- **Controller**: receives HTTP requests, applies rules and returns responses. Here: `Controllers/CoursesController.cs` and `AuthController.cs`.
- **Web API pattern (REST)**: resources sit at URLs (`/api/courses`), HTTP verbs map to CRUD (GET = read, POST = create, PUT = update, DELETE = delete), and status codes show the result (200, 201, 204, 400, 401, 403, 404, 500).
- **Layers**: Controller → Repository (DAL) → SQL Server. Controllers never write SQL.
- **One API, three approaches**: the course logic is written once in `CoursesControllerBase`. `AdoCoursesController` only sets the URL `/api/ado/courses` and picks the ADO.NET repository (a *keyed service* registered in `Program.cs`).

## 7.2 SQL Server Management Studio (SSMS)
- The tool used to connect to SQL Server, run `SchoolPortal.sql`, browse tables, run queries and draw database diagrams.

## 7.3 Database design
- **ER diagram**: see `docs/ER-Diagram.md`.
- **Normalization**: the design is in 3NF, which avoids repeated data (explained in the ER file).
- **Tables**: `Users`, `Courses`, `Enrollments`.
- **Joins and subqueries**: example queries are at the bottom of `Database/SchoolPortal.sql`. They show an INNER JOIN of students to courses, a LEFT JOIN that counts students per course, and a subquery that finds courses with no enrolments.

## 7.4 ADO.NET concepts (all in `SchoolPortal.Api/DataAccess/AdoNet/`)
| Concept | Where |
|---|---|
| `SqlConnection` | Opened in every repository method with `await using` and closed automatically |
| `SqlCommand` | Runs the stored procedures (`CommandType.StoredProcedure`) |
| `SqlDataReader` | `CourseRepository.GetAllAsync`, `UserRepository.GetByEmailAsync`. Forward-only and read-only, which makes it fast |
| `SqlDataAdapter` + `DataSet` | `CourseRepository.GetByIdAsync`. Disconnected: the data is filled into memory and the connection is closed |
| `ExecuteScalar` | Create/Update/Delete read back `SCOPE_IDENTITY()` or `@@ROWCOUNT` |
| Parameterized queries | `command.Parameters.Add("@Title", SqlDbType.NVarChar, 150)`. Values are never concatenated into SQL, which **prevents SQL injection** |
| Connection string management | `appsettings.json` → `ConnectionStrings:AdoNet`, injected through `IConfiguration` |
| No ORM | No Entity Framework. Every query and mapping is written by hand |

## 7.5 Visual Studio
- The IDE used to write, build, debug (F5 on IIS Express) and run tests (Test Explorer).

## 7.6 Unit testing
- **Unit test**: tests one class or method on its own. Dependencies are replaced with **mocks** (Moq), so tests are fast and never touch the real database.
- **AAA pattern**: *Arrange* (set up mocks and input), *Act* (call the method), *Assert* (check the result). Every test in `SchoolPortal.Tests` follows it.
- **Best practice**: run all tests before deploying.
- **Regression testing**: re-run the whole suite after every change so old features don't break (see README, Step 6).
- **xUnit**: `[Fact]` is a single test. `[Theory]` + `[InlineData]` runs the same test with several inputs.
- **Moq**: `Setup(...).ReturnsAsync(...)` fakes a result, `ThrowsAsync(...)` fakes a failure, and `Verify(..., Times.Once/Never)` checks a call happened or did not.
- **Jasmine**: `describe`, `it`, `expect`, `beforeEach`. **Karma** runs them in Chrome. **`$httpBackend`** fakes the API.

## 7.7 OOP with MVC
- **Encapsulation**: all SQL is hidden inside the repositories. Password logic is hidden in `PasswordHasher`.
- **Abstraction**: controllers depend on interfaces (`ICourseRepository`, `IAuthService`), not concrete classes.
- **Polymorphism**: the real `CourseRepository` and the Moq mock are used through the same interface.
- **Inheritance**: controllers inherit `ControllerBase`. `DataAccessException` inherits `Exception`.
- **Dependency Injection**: `Program.cs` registers the interfaces. ASP.NET Core supplies them to constructors, and tests pass mocks in.

## 8. Security
- **JWT**: on login, `JwtTokenService` creates a signed token containing the user's id, name, email and **role**. The browser stores it, and the AngularJS **interceptor** sends `Authorization: Bearer <token>` on every request. The API validates the signature, issuer, audience and expiry.
- **Role-based authorization**: `[Authorize]` on the controller means you must be logged in. `[Authorize(Roles = "Teacher")]` on Create/Update/Delete means a Student gets **403 Forbidden**.
- **Password hashing**: PBKDF2-SHA256 with a random salt and 100,000 iterations. Only the hash is stored, and the same password gives a different hash each time.
- **Frontend role UI**: `ng-if="vm.isTeacher"` hides the CRUD controls for Students. The **server still enforces** the rule, because hiding buttons alone is not security.

## Likely viva questions
1. *Why ADO.NET instead of Entity Framework?* It gives full control over SQL and is faster for simple queries. The trade-off is more code to write by hand.
2. *SqlDataReader vs SqlDataAdapter?* A reader is connected, forward-only and fast. An adapter fills a DataSet, works disconnected and can be modified offline.
3. *How do you prevent SQL injection?* With parameterized queries and stored procedures.
4. *What is the difference between 401 and 403?* 401 means not logged in (no token or a bad token). 403 means logged in but not allowed (wrong role).
5. *Why mock the repository?* Tests stay fast and repeatable, don't need a database, and can simulate failures.
6. *Where is the JWT secret?* In `appsettings.json` (`Jwt:Key`). In production it would go in User Secrets, environment variables or Azure Key Vault.
7. *What does the interceptor do?* It adds the token to every request, and on a 401 it logs the user out and redirects to the login page.
