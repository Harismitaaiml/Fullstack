# Phase 06: Full-Stack Assignments

| Folder | Assignment | Data access | Frontend | Tests |
|---|---|---|---|---|
| [`Part1-ADO.NET-AngularJS`](Part1-ADO.NET-AngularJS/README.md) | ADO.NET full-stack | ADO.NET + stored procedures | AngularJS | xUnit + Moq, Jasmine + Karma |
| [`Part2-EF-CodeFirst-React`](Part2-EF-CodeFirst-React/README.md) | EF Code First full-stack | EF Core Code First + migrations | React + Axios | xUnit + Moq, Jest, Selenium |
| [`Part3-EF-DbFirst-React`](Part3-EF-DbFirst-React/README.md) | EF DB First full-stack | EF Core Database First (scaffolded) | React + Axios | xUnit + Moq, Jest |

All three use the same app: a **School Portal** where Students and Teachers register and log in with JWT. Students can only read courses. Teachers can create, read, update and delete them.

Each folder has its own README with step-by-step instructions for running it on Windows with Visual Studio, SQL Server and IIS Express.

Demo accounts (all parts): `teacher@school.com` / `Teacher@123` and `student@school.com` / `Student@123`.

## API testing

Each part has a `.http` file (Visual Studio) and there is a shared Postman collection with assertions. See [`api-tests/README.md`](api-tests/README.md).
