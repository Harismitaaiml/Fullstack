# School Portal (Part 2): EF Core Code First + React

ASP.NET Core 8 Web API with **Entity Framework Core (Code First)** and SQL Server, plus a **React + Axios** frontend. It has JWT login, Student/Teacher roles, **xUnit + Moq**, **Jest + React Testing Library** and **Selenium** tests.

| Role    | Can do |
|---------|--------|
| Student | Log in, view courses (read-only) |
| Teacher | Log in, view, add, edit and delete courses |

```
SchoolPortalEF/
├── SchoolPortalEF.sln                  ← open in Visual Studio
├── SchoolPortalEF.Api/                 ← Web API
│   ├── Models/                           User, Course, Enrollment (Data Annotations)
│   ├── Data/AppDbContext.cs              DbContext: Fluent API + seed data
│   ├── Migrations/                       ← YOU create this with Add-Migration
│   ├── DataAccess/                       EF Core repositories
│   ├── Controllers/  Services/           same design as Part 1
│   └── wwwroot/                          ← the React build goes here
├── SchoolPortalEF.Tests/               ← xUnit + Moq (48 test cases)
├── SchoolPortalEF.Selenium/            ← Selenium E2E tests (7 test cases)
├── schoolportal-react/                 ← React app + Jest tests (19 tests)
└── docs/                               ← ER diagram + concept/viva notes
```

---

## YOUR STEPS (in order)

### Step 1: Open and build
1. Unzip the project to a folder.
2. `appsettings.json` already uses your server, `Server=PSILENL145`, and a new database called **SchoolPortalEfDb**. Nothing to change.
3. Double-click `SchoolPortalEF.sln`, then run **Build → Build Solution**. It should end with **3 succeeded**.

### Step 2: Create the database with migrations (EF Code First)
1. In Visual Studio, open **Tools → NuGet Package Manager → Package Manager Console**.
2. At the top of that panel, set **Default project** to **SchoolPortalEF.Api**.
3. Run:
   ```
   Add-Migration InitialCreate
   ```
   A `Migrations` folder appears with C# code generated from your model classes. 📸
4. Run:
   ```
   Update-Database
   ```
   EF creates **SchoolPortalEfDb** with all tables, constraints and seed data. 📸
5. In SSMS, refresh **Databases**. You should see **SchoolPortalEfDb**, with tables `Users`, `Courses`, `Enrollments` and `__EFMigrationsHistory`. 📸
6. (To show `Remove-Migration`) Add a property to a model, for example `public string? Room { get; set; }` on `Course`. Run `Add-Migration AddRoom`, then `Remove-Migration` to undo it, then delete the property again. 📸

### Step 3: Build the React app
Open Command Prompt in the `schoolportal-react` folder:
```
npm install
npm run build
```
This puts the finished React app into `SchoolPortalEF.Api\wwwroot`.

### Step 4: Run on IIS Express
1. In Visual Studio, set the run dropdown to **IIS Express**, then press **Ctrl+F5** (*Start Without Debugging*, so Selenium can run alongside it later).
2. The browser opens `https://localhost:44313/`.
3. Log in as `teacher@school.com` / `Teacher@123`, then as `student@school.com` / `Student@123`. 📸 Screenshot both views, plus adding a course and the Register page.

### Step 5: Backend unit tests (xUnit + Moq)
In **Test Explorer**, right-click **SchoolPortalEF.Tests** and choose **Run**. All 48 should pass. 📸
(Or, from the terminal: `dotnet test SchoolPortalEF.Tests`)

### Step 6: Frontend unit tests (Jest)
```
cd schoolportal-react
npm test
```
All 19 pass, and each test name is listed. 📸

### Step 7: Selenium E2E tests (run last, with the app running)
1. Keep the app running from Step 4.
2. In **Test Explorer**, right-click **SchoolPortalEF.Selenium** and choose **Run**.
3. Chrome windows open and click through the app by themselves. All 7 should pass. 📸
   - Selenium downloads the right ChromeDriver automatically. On a locked-down company network, use Edge instead: `set BROWSER=edge`, then run `dotnet test SchoolPortalEF.Selenium` from that same Command Prompt.

### Step 8: Regression test (show once)
1. In `CoursesController.cs`, find `request.Credits > 10` and change it to `> 20`.
2. Run the unit tests. `Create_InvalidData_ReturnsBadRequest(credits: 11)` fails. 📸
3. Undo the change and run again. Everything is green. 📸

### Step 9: GitHub
The same steps as Part 1 (`git init`, `add`, `commit`, `remote add`, `push`, then a branch and a pull request). Use a new repo called `SchoolPortalEF`.

---

## Requirement → test map

**Backend: xUnit + Moq (at least 5 required, 48 included)**
| Requirement | Tests |
|---|---|
| CRUD valid inputs | `CoursesControllerTests`: GetAll, GetById, Create, Update and Delete success cases |
| Edge cases (null/invalid) | `GetById_InvalidId` (0, -5), `Create_NullRequest`, `Create_InvalidData` (4 cases), `…UnknownCourse_ReturnsNotFound` |
| Exception handling | `SqlExceptionScenarioTests`: a REAL SqlException (unreachable server) is wrapped by the repository. `…WhenDatabaseFails_Returns500` (×3) and `Login_WhenDatabaseFails…`: the API returns 500 |
| Role-based access | `RoleAttributeTests` and `RoleAccessIntegrationTests` (Student 403 on create, update and delete; Teacher 201/204; anonymous 401) |
| Mock repository | `ICourseRepository` / `IUserRepository` mocked with Moq |
| EF repository | `CourseRepositoryTests` use the EF Core InMemory provider |

**Frontend: Jest + React Testing Library (at least 2 required; 2 services and 2 components included)**
| Requirement | Tests |
|---|---|
| Successful API response | `authService` login, `courseService` getAll/create, `CoursesPage` shows list, `LoginPage` success |
| Error/failure response | login 401, network error, 409, 500, 403, failed delete, `CoursesPage` API error |
| Role-based UI | `CoursesPage`: Student read-only vs Teacher with controls |
| API mocking | `jest.mock()` on the Axios client and on the services |

**Selenium (at least 4 required, 7 included)**
| Requirement | Test |
|---|---|
| Registration and login (Student and Teacher) | `Register_NewAccount_ThenLogin_ShowsCorrectRole` (×2), `Login_WrongPassword…` |
| Teacher CRUD through the browser | `Teacher_CanCreate_Read_Update_AndDelete_ACourse` |
| Student read-only enforcement | `Student_SeesCourses_ButNoCreateEditOrDeleteControls`, `Student_CallingTheApiDirectly…403` |
| Logout | `Logout_ClearsSession_AndBlocksTheCoursesPage` |

## Troubleshooting
- **`Add-Migration` is not recognized**: the Package Manager Console's Default project must be `SchoolPortalEF.Api`. Build the solution first.
- **`Update-Database` cannot connect**: check that the server name in `appsettings.json` matches SSMS.
- **The browser shows "React app has not been built yet"**: do Step 3, then refresh.
- **Selenium "unable to obtain driver" error**: no internet access for Selenium Manager. Try `BROWSER=edge`, or ask me to set up a local driver.
- **Selenium tests time out**: the app isn't running. Do Step 4 with Ctrl+F5 first.
