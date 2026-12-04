# Part 3: EF Core Database First + React

Part 3 is the **EF Core Database First slice** of the one shared Web API (`SchoolPortal.Api`). **The database is the source of truth**: tables are created in SQL Server first, then `Scaffold-DbContext` generates the C# classes.

| | Where |
|---|---|
| API URLs | `https://localhost:44312/api/dbfirst/courses`, `/api/dbfirst/auth/...` |
| SQL script (step 1) | `Database/SchoolPortalDbFirst.sql` → `SchoolPortalDbFirstDb` |
| Scaffolded classes (generated) | `SchoolPortal.Api/DataAccess/DbFirst/Models/` (`User`, `Course`, `Enrollment`) |
| Scaffolded DbContext (generated) | `SchoolPortal.Api/DataAccess/DbFirst/SchoolPortalContext.cs` |
| Data Annotations kept safe from re-scaffolding | `SchoolPortal.Api/DataAccess/DbFirst/Models/ModelMetadata.cs` (`partial` + `[ModelMetadataType]`) |
| Repositories | `SchoolPortal.Api/DataAccess/DbFirst/*Repository.cs` (map the scaffolded classes to the shared models) |
| Connection string | `appsettings.json` → `ConnectionStrings:DbFirst` |
| Frontend (React + Axios) | `schoolportal-react/`. Built into `SchoolPortal.Api/wwwroot/part3`, served at `/part3/` |
| Notes | `docs/Concepts-and-Viva-Notes.md`, `docs/ER-Diagram.md` |

## Scaffold command (Package Manager Console, Default project = SchoolPortal.Api, one line)

```
Scaffold-DbContext Name=ConnectionStrings:DbFirst Microsoft.EntityFrameworkCore.SqlServer -OutputDir DataAccess/DbFirst/Models -ContextDir DataAccess/DbFirst -Context SchoolPortalContext -Namespace SchoolPortal.Api.DataAccess.DbFirst.Models -ContextNamespace SchoolPortal.Api.DataAccess.DbFirst -NoOnConfiguring -Tables Users,Courses,Enrollments -Force
```

## Steps

1. **Database first.** In SSMS, run `Database/SchoolPortalDbFirst.sql`.
2. **Scaffold.** Run the command above, then build. The generated files are overwritten with what's in the database.
3. **Schema-change demo.** In SSMS, run `ALTER TABLE dbo.Courses ADD Room NVARCHAR(20) NULL;` and re-run the scaffold command. `Models/Course.cs` gains `Room`. Then clean up with `ALTER TABLE dbo.Courses DROP COLUMN Room;` and scaffold again.
4. **React build.**
   ```
   cd Part3-EF-DbFirst-React\schoolportal-react
   npm install
   npm run build
   ```
5. **Run.** Open `SchoolPortal.sln`, choose **IIS Express**, press **Ctrl+F5**, and open `https://localhost:44312/part3/`.
6. **Tests.** Run `dotnet test SchoolPortal.Tests` (see `DbFirst_*` and the `dbfirst` cases), and `npm test` in `schoolportal-react` (19 tests).

## Requirement → where
| Requirement | Covered by |
|---|---|
| Database created first in SQL Server | `Database/SchoolPortalDbFirst.sql` |
| Scaffold-DbContext generates models and DbContext | `DataAccess/DbFirst/` + the command above |
| Manual model updates by re-scaffolding | Step 3 |
| Data Annotations on scaffolded classes | `ModelMetadata.cs` |
| ≥5 xUnit tests, mocked repository | `SchoolPortal.Tests` |
| Jest for ≥2 components/services | `schoolportal-react/src/__tests__/` |
