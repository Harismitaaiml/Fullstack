# Concepts and Viva Notes (Part 3, Section 7)

> **One shared API:** Part 3 is the **EF Core Database First** slice of `SchoolPortal.Api`: URLs under `/api/dbfirst`, scaffolded code in `SchoolPortal.Api/DataAccess/DbFirst/`, React app served at `/part3/`.

## 7.1 MVC / Web API
- **Model**: the scaffolded classes in `DataAccess/DbFirst/Models/` (`User`, `Course`, `Enrollment`), mapped to the shared API models in `Models/` (`Course`, `User`, DTOs).
- **Controller**: `CoursesController`, `AuthController`. They handle requests, apply rules and return status codes.
- **View**: the React app. The API returns JSON, and React renders it.
- **REST**: GET = read, POST = create, PUT = update, DELETE = delete. Status codes: 200/201/204/400/401/403/404/500.
- **Layers**: Controller → Repository → DbContext → SQL Server.

## 7.2 SSMS
- Used to check the database EF created, browse tables, run queries and draw the diagram.

## 7.3 Database design
- ER diagram: `docs/ER-Diagram.md`. The design is normalized to 3NF.
- **Joins in EF** (LINQ), with the SQL equivalent:
  ```csharp
  var list = await db.Enrollments
      .Include(e => e.User)          // INNER JOIN Users
      .Include(e => e.Course)        // INNER JOIN Courses
      .Select(e => new { Student = e.User!.Name, Course = e.Course!.Title })
      .ToListAsync();
  // Subquery: courses nobody has enrolled in
  var empty = await db.Courses.Where(c => !c.Enrollments.Any()).ToListAsync();
  ```

## 7.4 Entity Framework Database First
| Concept | Where in this project |
|---|---|
| **Database is the source of truth** | `Database/SchoolPortalDbFirst.sql` is written first. Schema changes start in SQL Server |
| **Scaffold-DbContext** | Reverse-engineers the tables into `DataAccess/DbFirst/Models/*.cs` and `DataAccess/DbFirst/SchoolPortalContext.cs` |
| **DbContext** | `SchoolPortalContext`: `DbSet<>` per table, Fluent API config read from the DB (keys, indexes, FKs, defaults) |
| **Manual model updates** | After `ALTER TABLE`, re-run `Scaffold-DbContext ... -Force` (README, Step 3) |
| **Data Annotations on scaffolded classes** | `DataAccess/DbFirst/Models/ModelMetadata.cs` uses `partial` classes + `[ModelMetadataType]`, so re-scaffolding never deletes them |
| **Connection string** | `appsettings.json`. The scaffold command reads it with `Name=ConnectionStrings:DbFirst` |
| **`DateOnly`** | SQL `date` columns scaffold to `DateOnly` in EF Core 8 |
| **Mapping** | `DbFirst/CourseRepository` maps the scaffolded classes to the shared `Course` model, so the API's JSON stays the same when the database is re-scaffolded |

**Code First vs Database First:** In Code First you write C# classes and migrations create the DB. In Database First you write the DB, and scaffolding creates the C#. DB First suits existing or DBA-owned databases.

## 7.5 Visual Studio and EF
- Visual Studio is used for building, IIS Express, Test Explorer and the **Package Manager Console** (where Scaffold-DbContext runs).

## 7.6 Unit testing
- **AAA** (Arrange, Act, Assert) is used in every test.
- **Moq** mocks the repository, so tests never touch SQL Server.
- **EF InMemory** tests the real repository logic without SQL Server.
- **Jest**: `describe`, `test`, `expect`, and `jest.mock()` to fake modules. **React Testing Library** renders components and queries them the way a user would (`getByLabelText`, `getByRole`). **user-event** simulates typing and clicking.
- **Regression testing**: re-run all the tests after every change.

## 7.7 OOP with MVC
- **Encapsulation**: database code is inside repositories, and hashing is inside `PasswordHasher`.
- **Abstraction**: controllers depend on interfaces (`ICourseRepository`).
- **Polymorphism**: the real repository and the Moq mock are interchangeable.
- **Inheritance**: `SchoolPortalContext : DbContext`, `CoursesController : ControllerBase`.
- **Dependency Injection**: registered in `Program.cs`.

## 8. Security
- **JWT**: created at login and stored in `localStorage`. The **Axios request interceptor** (`src/api/client.js`) adds `Authorization: Bearer <token>`. The response interceptor logs the user out on a 401.
- **Roles**: `[Authorize(Roles = "Teacher")]` on create/update/delete gives a Student 403.
- **Passwords**: PBKDF2 hashes. `PasswordHash` has `[JsonIgnore]`, so it never reaches the browser.

## 11. React integration
- **Axios** is the HTTP client (`api/client.js`, `services/*.js`).
- **React Router** (`HashRouter`) handles the pages. `ProtectedRoute` blocks the courses page when you're logged out.
- **Role-based rendering**: in `CoursesPage.jsx`, `{teacher && <form …>}` and `{teacher && <td>Edit/Delete</td>}`.

## Likely viva questions
1. *Code First vs Database First?* Code First means you write classes and EF creates the DB. Database First means the DB exists and EF generates the classes from it.
2. *Why not edit the scaffolded files?* `-Force` overwrites them. Custom code goes in partial classes, in separate files.
3. *What does `-NoOnConfiguring` do?* It stops EF from hard-coding the connection string in the DbContext. It's registered in `Program.cs` instead.
4. *Why mock the repository instead of the DbContext?* It's simpler and stable, and tests only the controller logic. The repository itself is tested with InMemory.
5. *Why is the 403 check needed if the buttons are hidden?* Anyone can call the API directly, so the server must enforce the roles.
