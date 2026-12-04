# API testing

The API is tested at three levels:

| Level | What | Where |
|---|---|---|
| **Automated** | `RoleAccessIntegrationTests`: the real API runs in memory and receives real HTTP requests with real JWT tokens. Checks 401 (no token), 403 (Student create/update/delete), and 201/204 (Teacher) | `*.Tests/RoleAuthorizationTests.cs` in every part (`dotnet test`) |
| **Manual, in Visual Studio** | 15 requests covering login, roles, CRUD, validation and errors, each labelled with the expected status code | `SchoolPortal*.Api/*.http` in every part |
| **Manual + assertions, in Postman** | 16 requests, each with `pm.test` assertions. Run them all with the Collection Runner | `api-tests/SchoolPortal.postman_collection.json` |

Swagger UI is also available at `https://localhost:<port>/swagger` while the app runs.

## Option A: `.http` file in Visual Studio (no install)
1. Start the app with **IIS Express** (Ctrl+F5).
2. In Solution Explorer, open `SchoolPortalEF.Api.http` (or the one for Part 1 or Part 3).
3. Click **Send request** above request 1, then request 2. They save the Teacher and Student tokens.
4. Click **Send request** on the rest, top to bottom. The response appears on the right. Check that each status code matches the comment above the request.

## Option B: Postman Collection Runner
1. Start the app with **IIS Express** (Ctrl+F5).
2. In Postman, go to **Import** and choose `api-tests/SchoolPortal.postman_collection.json`.
3. Go to **Settings → General** and turn **SSL certificate verification** OFF (IIS Express uses a development certificate).
4. Open the collection's **Variables** tab and set `baseUrl`:
   - Part 1: `https://localhost:44312`
   - Part 2: `https://localhost:44313`
   - Part 3: `https://localhost:44314`
5. Click **Run collection**, then **Run**. All requests run in order, and every test should be green.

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
