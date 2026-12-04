# API testing (one API, three approaches)

The single Web API runs at `https://localhost:44312`. Each part has its own URL prefix:

| Part | Prefix | Database |
|---|---|---|
| 1 ADO.NET | `/api/ado` | SchoolPortalDb |
| 2 EF Code First | `/api/codefirst` | SchoolPortalEfDb |
| 3 EF Database First | `/api/dbfirst` | SchoolPortalDbFirstDb |

The API is tested at three levels:

| Level | What | Where |
|---|---|---|
| **Automated** | `RoleAccessIntegrationTests`: the real API runs in memory with real JWTs. Every test runs once per approach: 401 (no token), 403 (Student create/update/delete), 201/204 (Teacher) | `SchoolPortal.Tests` (`dotnet test SchoolPortal.Tests`) |
| **Manual, in Visual Studio** | 15 requests with expected status codes. Switch parts by changing `@approach` | `SchoolPortal.Api/SchoolPortal.Api.http` |
| **Manual + assertions, in Postman** | 48 requests (3 folders × 16), each with `pm.test` assertions | `api-tests/SchoolPortal.postman_collection.json` |

Swagger UI: `https://localhost:44312/swagger`

## Postman Collection Runner
1. Start the app: open `SchoolPortal.sln`, choose **IIS Express**, press **Ctrl+F5**.
2. In Postman, go to **Import** and drop in `api-tests/SchoolPortal.postman_collection.json`. If Postman asks to **upgrade to v3 YAML**, click Upgrade. If an older "School Portal API tests" collection is still listed, delete it first.
3. Go to **Settings → General** and turn **SSL certificate verification** OFF.
4. `baseUrl` is already `https://localhost:44312`.
5. Open the collection's **⋯** menu, choose **Run**, then **Start run** (Run method: **Local**). It runs all three folders in order.

Each folder (Part 1, Part 2, Part 3) runs the same 16 checks against its own approach:

| # | Request | Expected |
|---|---|---|
| 1 | Login as Teacher | 200 + JWT, role Teacher |
| 2 | Login as Student | 200 + JWT, role Student |
| 3 | Wrong password | 401 |
| 4 | Courses without a token | 401 |
| 5 | Student reads courses | 200 |
| 6 | Student creates | **403** |
| 7 | Teacher creates | 201 |
| 8 | Teacher reads by id | 200 |
| 9 | Teacher updates | 204 |
| 10 | Credits = 11 | 400 |
| 11 | Student deletes | **403** |
| 12 | Teacher deletes | 204 |
| 13 | Read the deleted course | 404 |
| 14 | Register a new Student | 201 |
| 15 | Register a duplicate email | 409 |
| 16 | Register with a future date of birth | 400 |
