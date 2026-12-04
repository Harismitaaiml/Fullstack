# School Portal: ADO.NET Full-Stack (Phase 06)

ASP.NET Core 8 Web API (ADO.NET + SQL Server) with an AngularJS frontend, JWT login and Student/Teacher roles.

| Role    | Can do                                   |
|---------|------------------------------------------|
| Student | Log in, view courses (read-only)         |
| Teacher | Log in, view, add, edit and delete courses |

```
SchoolPortal/
├── SchoolPortal.sln                ← open this in Visual Studio
├── Database/SchoolPortal.sql       ← run in SSMS (tables, stored procedures, demo data)
├── SchoolPortal.Api/               ← ASP.NET Core Web API
│   ├── Controllers/                  AuthController, CoursesController
│   ├── DataAccess/                   ADO.NET repositories (SqlConnection, SqlCommand,
│   │                                 SqlDataReader, SqlDataAdapter + DataSet)
│   ├── Models/                       User, Course, DTOs
│   ├── Services/                     AuthService, JwtTokenService, PasswordHasher
│   ├── wwwroot/                      AngularJS app (index.html, app/, views/, css/)
│   └── appsettings.json              connection string + JWT settings
├── SchoolPortal.Tests/             ← xUnit + Moq tests (43 test cases)
├── frontend-tests/                 ← Jasmine + Karma tests (21 specs)
└── docs/                           ← ER diagram + concept/viva notes
```

---

## YOUR STEPS (do these in order)

### Step 1: Install the tools (once)
1. **Visual Studio 2022 Community**. In the installer, tick the **"ASP.NET and web development"** workload. This also installs .NET 8, IIS Express and SQL Server LocalDB.
2. **SQL Server 2022 Express** and **SQL Server Management Studio (SSMS)**. During setup, note the instance name. It is normally `SQLEXPRESS`.
3. **Node.js LTS** (needed only for the Jasmine/Karma tests).
4. **Git**, plus a **GitHub account**.
5. **Google Chrome** (Karma runs the tests in it).

### Step 2: Create the database
1. Open SSMS and connect to `localhost\SQLEXPRESS` with Windows Authentication.
2. Open `Database/SchoolPortal.sql`, then press **F5** (Execute).
3. Check it worked: expand *Databases → SchoolPortalDb → Tables*. You should see `Users`, `Courses` and `Enrollments`.
4. 📸 Screenshot this for your report.

> If your server name is different (for example you used LocalDB), change the connection string in `SchoolPortal.Api/appsettings.json`:
> - SQL Express: `Server=localhost\\SQLEXPRESS;Database=SchoolPortalDb;Trusted_Connection=True;TrustServerCertificate=True;`
> - LocalDB: `Server=(localdb)\\MSSQLLocalDB;Database=SchoolPortalDb;Trusted_Connection=True;TrustServerCertificate=True;`

### Step 3: Open, build and run on IIS Express
1. Double-click `SchoolPortal.sln` to open it in Visual Studio.
2. Run **Build → Build Solution** (Ctrl+Shift+B). NuGet packages download automatically on the first build.
3. In the toolbar's run dropdown (green ▶ button), choose **IIS Express**, then press **F5**.
4. If prompted, trust the IIS Express SSL certificate (click *Yes*).
5. The browser opens the app. Log in with:
   - Teacher: `teacher@school.com` / `Teacher@123`
   - Student: `student@school.com` / `Student@123`
6. Swagger is at `https://localhost:44312/swagger`. Call `/api/auth/login`, copy the `token`, click **Authorize** and paste it.
7. 📸 Screenshots to take: the Teacher view (form and Edit/Delete buttons), the Student view (read-only), a new course added, the Register page, and Swagger.
8. **Prove the password is hashed:** register a new user, then in SSMS run `SELECT * FROM Users`. The `PasswordHash` column holds a hash, not the password. 📸

### Step 4: Run the backend unit tests (xUnit + Moq)
1. In Visual Studio, open **Test → Test Explorer**, then click **Run All**.
2. All 43 tests should be green. 📸
   - Alternatively, run in a terminal from the root folder: `dotnet test`

### Step 5: Run the frontend unit tests (Jasmine + Karma)
```bash
cd frontend-tests
npm install
npm test
```
The 21 specs run in headless Chrome, and each test name prints with a ✓. 📸

### Step 6: Regression testing (show it once)
1. Make a small change. For example, in `CoursesController.cs` `Validate()`, change `request.Credits > 10` to `request.Credits > 20`.
2. Run the tests again. `Create_InvalidData_ReturnsBadRequest(credits: 11)` now **fails**. 📸
3. Undo the change and run again. Everything passes. 📸
   This is regression testing: re-running the tests after a code change catches what broke.

### Step 7: Put it on GitHub (source control)
```bash
cd SchoolPortal
git init
git add .
git commit -m "Initial commit: ADO.NET Web API, AngularJS frontend, tests"
git branch -M main
git remote add origin https://github.com/<your-username>/SchoolPortal.git
git push -u origin main
```
- Create the empty repo on github.com first: **New repository**, name it `SchoolPortal`, and do **not** add a README.
- To show check-out/check-in, make a branch (`git checkout -b feature/update-readme`), edit something, then `git add`, `git commit` and `git push`. Open a Pull Request on GitHub and merge it. Then run `git checkout main` and `git pull`. 📸
- To show pull: clone the repo into another folder (`git clone <url>`).

### Step 8: Write your report
Use `docs/Concepts-and-Viva-Notes.md` for section 7 (MVC, SSMS, database design, ADO.NET, unit testing, OOP). Use `docs/ER-Diagram.md` for the ER diagram (GitHub renders it automatically). Add your screenshots.

---

## API endpoints

| Method | URL | Who | Result |
|---|---|---|---|
| POST | `/api/auth/register` | anyone | 201 created / 400 invalid / 409 email taken |
| POST | `/api/auth/login` | anyone | 200 + JWT / 401 |
| GET | `/api/courses` | Student, Teacher | 200 list |
| GET | `/api/courses/{id}` | Student, Teacher | 200 / 400 / 404 |
| POST | `/api/courses` | Teacher | 201 / 400 / **403 for Student** |
| PUT | `/api/courses/{id}` | Teacher | 204 / 400 / 404 / 403 |
| DELETE | `/api/courses/{id}` | Teacher | 204 / 404 / 403 |

## Test coverage map (assignment requirement → test)

**Backend (xUnit + Moq). Required: at least 5 tests. Included: 43.**
| Requirement | Tests |
|---|---|
| CRUD valid inputs | `GetAll_ReturnsOk…`, `GetById_ExistingId…`, `Create_ValidRequest…`, `Update_ExistingCourse…`, `Delete_ExistingCourse…` |
| Edge cases (null / invalid) | `GetById_InvalidId…` (0, -5), `Create_NullRequest…`, `Create_InvalidData…` (empty title, credits 0/11), `…UnknownCourse_ReturnsNotFound` |
| Exception handling (SqlException scenarios) | `SqlExceptionScenarioTests`: a REAL SqlException (unreachable server) is wrapped by the DAL. `GetAll_/Create_/Delete_WhenDatabaseFails_Returns500` and `Login_WhenDatabaseFails…`: the API returns 500 |
| Role-based access | `RoleAttributeTests` and `RoleAccessIntegrationTests` (Student → 403, Teacher → 201/204, no token → 401) |
| Mocked DAL | Every test mocks `ICourseRepository` / `IUserRepository` with Moq. No test touches SQL Server. |

> **Why `DataAccessException`?** `SqlException` has no public constructor, so Moq cannot create one. The repositories catch `SqlException` and re-throw it wrapped in `DataAccessException`, so tests can simulate a database failure. Mention this in your viva.

**Frontend (Jasmine + Karma). Required: at least 2 controllers/services. Included: 2 services, 2 controllers and the interceptor.**
| Requirement | Specs |
|---|---|
| Successful API response | `AuthService` login success, `CourseService` getAll/create, `CoursesController` loads list |
| Error/failure response | login 401, server unreachable, 500 → message, 403 → message, failed delete |
| Role-based UI (Student vs Teacher) | `Student: sees a read-only view…`, `Teacher: sees the add form and edit/delete buttons…` |
| Mock HTTP with `$httpBackend` | All specs |

## Troubleshooting
- **"A network-related error… SQL Server"**: the server name in `appsettings.json` is wrong, or the SQL Server service is stopped (check *Services* → `SQL Server (SQLEXPRESS)`).
- **Login says "Database error"**: same cause as above. Also confirm Step 2 ran.
- **`npm test` cannot find a browser**: Karma uses Chrome or Edge automatically. If neither is found, run `set CHROME_BIN=<full path to chrome.exe or msedge.exe>`, then run again.
- **Port already in use**: change `applicationUrl` / `sslPort` in `Properties/launchSettings.json`.
- **Integration tests fail to start**: make sure `SchoolPortal.sln` sits in the root folder, next to the two project folders.
