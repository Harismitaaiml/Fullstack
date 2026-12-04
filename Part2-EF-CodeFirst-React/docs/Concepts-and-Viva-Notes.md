# Concepts and Viva Notes (Part 2, Section 8)

> **One shared API:** Part 2 is the **EF Core Code First** slice of `SchoolPortal.Api`: URLs under `/api/codefirst`, code in `SchoolPortal.Api/DataAccess/CodeFirst/`, React app served at `/part2/`.

## 8.1 MVC / Web API
- **Model**: the Code First entities in `DataAccess/CodeFirst/Entities/` (`User`, `Course`, `Enrollment`), mapped to the shared API models in `Models/` (`Course`, `User`, DTOs).
- **Controller**: `CoursesController`, `AuthController`. They handle requests, apply rules and return status codes.
- **View**: the React app. The API returns JSON, and React renders it.
- **REST**: GET = read, POST = create, PUT = update, DELETE = delete. Status codes: 200/201/204/400/401/403/404/500.
- **Layers**: Controller → Repository → DbContext → SQL Server.

## 8.2 SSMS
- Used to check the database EF created, browse tables, run queries and draw the diagram.

## 8.3 Database design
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

## 8.4 Entity Framework Code First
| Concept | Where in this project |
|---|---|
| **Model classes** | `DataAccess/CodeFirst/Entities/*.cs`. You write the C# classes first, and EF makes the tables |
| **DbContext** | `DataAccess/CodeFirst/AppDbContext.cs`. It has a `DbSet<>` per table and tracks changes |
| **Data Annotations** | `[Key]`, `[Required]`, `[MaxLength]`, `[Column(TypeName="date")]`, `[Table]`, `[Range]` on the models |
| **Fluent API** | `OnModelCreating`: unique index on Email, check constraints, relationships (`HasOne/WithMany/HasForeignKey`), delete behaviour |
| **Seed data** | `HasData(...)` in `OnModelCreating`. Inserted by the migration |
| **Migrations** | In `DataAccess/CodeFirst/Migrations/`. `Add-Migration <Name> -Context AppDbContext -OutputDir DataAccess/CodeFirst/Migrations` generates code, `Update-Database -Context AppDbContext` applies it, and `Remove-Migration -Context AppDbContext` undoes the last unapplied one. `-Context` is needed because the one API has two DbContexts |
| **Connection string** | `appsettings.json` → `ConnectionStrings:CodeFirst` → `AddDbContext<AppDbContext>(o => o.UseSqlServer(...))` in `Program.cs` |
| **Change tracking** | `UpdateAsync` loads the entity, changes its properties and calls `SaveChangesAsync()`. EF writes the UPDATE |
| **`AsNoTracking()`** | Used for read-only queries, which is faster |

**ADO.NET (Part 1) vs EF Core (Part 2):** ADO.NET means you write the SQL and map the columns by hand. EF lets you write LINQ, and EF generates the SQL and does the mapping. EF is faster to develop with, while ADO.NET gives more control.

**Delete behaviour choice:** Users → Courses is set to `Restrict`. SQL Server forbids two cascade paths to `Enrollments` (Users → Enrollments, and Users → Courses → Enrollments), so only the direct paths cascade.

## 8.5 Visual Studio and EF
- Visual Studio is used for building, IIS Express, Test Explorer and the **Package Manager Console** (where the migrations run).

## 8.6 Unit testing
- **AAA** (Arrange, Act, Assert) is used in every test.
- **Moq** mocks the repository, so tests never touch SQL Server.
- **EF InMemory** tests the real repository logic without SQL Server.
- **Jest**: `describe`, `test`, `expect`, and `jest.mock()` to fake modules. **React Testing Library** renders components and queries them the way a user would (`getByLabelText`, `getByRole`). **user-event** simulates typing and clicking.
- **Regression testing**: re-run all the tests after every change.

## 8.7 Selenium testing
- **What it is**: a real browser automated by code. It clicks, types and reads the page.
- **Why**: it tests the whole flow (React → API → EF → SQL Server), catching integration and UI bugs that unit tests miss.
- **Best practice**: run it **after** the unit tests pass, as the final check.
- **In this project**: `BrowserTestBase` opens Chrome or Edge, `WebDriverWait` waits for elements, and elements are found by `id` / CSS / XPath.
- **Selenium Manager** downloads the matching ChromeDriver automatically.

## 8.8 OOP with MVC
- **Encapsulation**: database code is inside repositories, and hashing is inside `PasswordHasher`.
- **Abstraction**: controllers depend on interfaces (`ICourseRepository`).
- **Polymorphism**: the real repository and the Moq mock are interchangeable.
- **Inheritance**: `AppDbContext : DbContext`, `CoursesController : ControllerBase`, `SchoolPortalE2ETests : BrowserTestBase`.
- **Dependency Injection**: registered in `Program.cs`.

## 9. Security
- **JWT**: created at login and stored in `localStorage`. The **Axios request interceptor** (`src/api/client.js`) adds `Authorization: Bearer <token>`. The response interceptor logs the user out on a 401.
- **Roles**: `[Authorize(Roles = "Teacher")]` on create/update/delete gives a Student 403. A Selenium test proves this even when the API is called directly.
- **Passwords**: PBKDF2 hashes. `PasswordHash` has `[JsonIgnore]`, so it never reaches the browser.

## 12. React integration
- **Axios** is the HTTP client (`api/client.js`, `services/*.js`).
- **React Router** (`HashRouter`) handles the pages. `ProtectedRoute` blocks the courses page when you're logged out.
- **Role-based rendering**: in `CoursesPage.jsx`, `{teacher && <form …>}` and `{teacher && <td>Edit/Delete</td>}`.

## Likely viva questions
1. *Code First vs Database First?* Code First means you write classes and EF creates the DB. Database First means the DB exists and EF generates the classes from it.
2. *What does a migration contain?* `Up()` (apply the change) and `Down()` (undo it), as C#.
3. *Data Annotations vs Fluent API?* Annotations are simple attributes on properties. Fluent API is more powerful (composite indexes, relationships, check constraints) and keeps the models clean.
4. *Why mock the repository instead of the DbContext?* It's simpler and stable, and tests only the controller logic. The repository itself is tested with InMemory.
5. *Unit vs Selenium tests?* Unit tests are fast and test one piece in isolation. Selenium is slow and tests the whole app through a browser.
6. *Why is the 403 check needed if the buttons are hidden?* Anyone can call the API directly, so the server must enforce the roles.
