# ER Diagram: SchoolPortalDbFirstDb (created by the SQL script, then scaffolded)

```mermaid
erDiagram
    USERS ||--o{ COURSES : "creates (Teacher)"
    USERS ||--o{ ENROLLMENTS : "enrolls (Student)"
    COURSES ||--o{ ENROLLMENTS : "has"

    USERS {
        int UserId PK
        nvarchar Name
        date DateOfBirth
        nvarchar Designation "Student | Teacher"
        nvarchar Email UK
        nvarchar PasswordHash
        datetime2 CreatedAt
    }
    COURSES {
        int CourseId PK
        nvarchar Title
        nvarchar Description
        int Credits "1-10"
        int CreatedBy FK
        datetime2 CreatedAt
    }
    ENROLLMENTS {
        int EnrollmentId PK
        int UserId FK
        int CourseId FK
        date EnrolledOn
    }
```

**Relationships**
- One **User** (Teacher) can create many **Courses**: 1 : N, through `Courses.CreatedBy`.
- **Users** and **Courses** are many-to-many through **Enrollments**. A student can take many courses, and a course has many students.

**Normalization**
- **1NF**: every column holds one value, and every table has a primary key.
- **2NF**: each table has a single-column key, so there are no partial dependencies.
- **3NF**: no column depends on another non-key column. Course details live only in `Courses`. `Enrollments` stores only the two IDs, not names or titles.

**Constraints used**: PRIMARY KEY, FOREIGN KEY, UNIQUE (`Email`, and `UserId+CourseId`), CHECK (`Designation`, `Credits`), DEFAULT (`CreatedAt`).

> After `Update-Database`, you can also draw it in SSMS, right-click *SchoolPortalDb → Database Diagrams → New Database Diagram* and add all three tables. Take a screenshot.
