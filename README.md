# Phase 06: Full-Stack School Portal (one API, three data-access approaches)

One **ASP.NET Core 8 Web API** (`SchoolPortal.Api`) serves all three assignments. Each part uses a different way of talking to SQL Server and has its **own database**. The same API also hosts all three frontends.

| Part | Data access | API URL | Database | Frontend (served by the API) |
|---|---|---|---|---|
| 1 | ADO.NET + stored procedures | `/api/ado/...` | SchoolPortalDb | AngularJS at `/part1/` |
| 2 | EF Core **Code First** (migrations) | `/api/codefirst/...` | SchoolPortalEfDb | React + Axios at `/part2/` |
| 3 | EF Core **Database First** (scaffolded) | `/api/dbfirst/...` | SchoolPortalDbFirstDb | React + Axios at `/part3/` |

**Students** can only read courses. **Teachers** can create, read, update and delete them. Login uses a JWT, and passwords are stored as PBKDF2 hashes.
Demo accounts (in every database): `teacher@school.com` / `Teacher@123` and `student@school.com` / `Student@123`.

```
Fullstack/
├── SchoolPortal.sln                  ← open this ONE solution in Visual Studio
├── SchoolPortal.Api/                 ← THE one Web API (IIS Express: https://localhost:44312)
│   ├── Controllers/                    CoursesControllerBase + AuthControllerBase (logic written once),
│   │                                   plus a thin controller per approach that sets its URL
│   ├── DataAccess/
│   │   ├── AdoNet/                     Part 1: SqlConnection, SqlCommand, SqlDataReader, SqlDataAdapter
│   │   ├── CodeFirst/                  Part 2: Entities/, AppDbContext, Migrations/
│   │   └── DbFirst/                    Part 3: scaffolded Models/ and SchoolPortalContext
│   ├── Models/  Services/              shared models, JWT, password hashing
│   ├── wwwroot/                        landing page + part1/ (AngularJS) + part2/ part3/ (React builds)
│   └── SchoolPortal.Api.http           manual API tests (Visual Studio)
├── SchoolPortal.Tests/               ← xUnit + Moq for all three approaches
├── SchoolPortal.Selenium/            ← Selenium end-to-end tests (Part 2 UI)
├── api-tests/                        ← Postman collection (48 requests: 16 per approach)
├── Part1-ADO.NET-AngularJS/          ← Database/SchoolPortal.sql, Karma tests, docs
├── Part2-EF-CodeFirst-React/         ← React source + Jest tests, docs
└── Part3-EF-DbFirst-React/           ← Database/SchoolPortalDbFirst.sql, React source + Jest tests, docs
```

---

## Setup (once)

1. **Databases** (they already exist on PSILENL145 if you've done this before):
   - Part 1: in SSMS, run `Part1-ADO.NET-AngularJS/Database/SchoolPortal.sql`
   - Part 3: in SSMS, run `Part3-EF-DbFirst-React/Database/SchoolPortalDbFirst.sql`
   - Part 2: created by EF migrations (see the Part 2 README): `Update-Database -Context AppDbContext`
2. **Connection strings** are in `SchoolPortal.Api/appsettings.json` (`AdoNet`, `CodeFirst`, `DbFirst`), all set to `Server=PSILENL145`.
3. **Build the two React apps** into the API:
   ```
   cd Part2-EF-CodeFirst-React\schoolportal-react
   npm install
   npm run build
   cd ..\..\Part3-EF-DbFirst-React\schoolportal-react
   npm install
   npm run build
   ```

## Run

Open `SchoolPortal.sln`, choose **IIS Express**, and press **Ctrl+F5**. The browser opens `https://localhost:44312/`, a landing page with links to all three parts. Swagger is at `/swagger`.

## Tests

| Suite | Command | Count |
|---|---|---|
| xUnit + Moq (all three approaches) | `dotnet test SchoolPortal.Tests` | 79 |
| Jasmine + Karma (Part 1) | `cd Part1-ADO.NET-AngularJS\frontend-tests` then `npm install` then `npm test` | 21 |
| Jest (Part 2) | `cd Part2-EF-CodeFirst-React\schoolportal-react` then `npm test` | 19 |
| Jest (Part 3) | `cd Part3-EF-DbFirst-React\schoolportal-react` then `npm test` | 19 |
| Selenium (Part 2 UI, app must be running) | `dotnet test SchoolPortal.Selenium` | 7 |
| Postman (all three approaches, app must be running) | Collection Runner, see `api-tests/README.md` | 48 requests |

Stop IIS Express (`taskkill /IM iisexpress.exe /F`) before running `dotnet test SchoolPortal.Tests` after a code change. Otherwise the running app locks the API's files.

## How "one API, three approaches" works

- `Program.cs` registers each approach's repositories as **keyed services** (`"ado"`, `"codefirst"`, `"dbfirst"`).
- The course and login logic is written **once** (`CoursesControllerBase`, `AuthControllerBase`). Three small controllers inherit it. Each sets its URL (`/api/ado/courses`, ...) and asks for its own keyed repository.
- Every repository maps its own types (SqlDataReader rows, Code First entities, scaffolded classes) to the shared `Models.Course` / `Models.User`. So the JSON looks identical whichever approach answers.
- The same JWT format and the same Teacher/Student rules apply to all three.

See each Part folder's README for that assignment's specific steps (migrations, scaffolding, demos).
