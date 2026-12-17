# Database Design: TaskManagementDb

**DBMS:** SQL Server (LocalDB for development) · **ORM:** Entity Framework Core 11 (code-first migrations)

## ER Diagram

```mermaid
erDiagram
    USERS ||--o{ TASKS : "creates (CreatedByUserId)"
    USERS |o--o{ TASKS : "is assigned (AssignedToUserId)"
    CATEGORIES |o--o{ TASKS : "groups (CategoryId)"

    USERS {
        int Id PK
        nvarchar(100) FullName
        nvarchar(150) Email UK
        nvarchar(max) PasswordHash
        nvarchar(20) Role "Admin | User"
        datetime2 CreatedAt
    }
    CATEGORIES {
        int Id PK
        nvarchar(50) Name UK
        nvarchar(250) Description
    }
    TASKS {
        int Id PK
        nvarchar(200) Title
        nvarchar(2000) Description
        nvarchar(20) Status "Pending | InProgress | Completed"
        nvarchar(20) Priority "Low | Medium | High"
        datetime2 DueDate
        datetime2 CreatedAt
        datetime2 UpdatedAt
        int CategoryId FK
        int AssignedToUserId FK
        int CreatedByUserId FK
    }
```

## Tables

### Users
| Column | Type | Rules |
|---|---|---|
| Id | int, identity | Primary key |
| FullName | nvarchar(100) | Required |
| Email | nvarchar(150) | Required, **unique** (one account per email) |
| PasswordHash | nvarchar(max) | BCrypt hash (work factor 11). Plain passwords are never stored |
| Role | nvarchar(20) | `Admin` or `User`, stored as text for readability |
| CreatedAt | datetime2 | UTC |

### Categories
| Column | Type | Rules |
|---|---|---|
| Id | int, identity | Primary key |
| Name | nvarchar(50) | Required, **unique** |
| Description | nvarchar(250) | Optional |

### Tasks
| Column | Type | Rules |
|---|---|---|
| Id | int, identity | Primary key |
| Title | nvarchar(200) | Required (API validation: 3–200 chars) |
| Description | nvarchar(2000) | Optional |
| Status | nvarchar(20) | `Pending` / `InProgress` / `Completed` |
| Priority | nvarchar(20) | `Low` / `Medium` / `High` |
| DueDate | datetime2 | Optional; cannot be in the past when creating |
| CreatedAt / UpdatedAt | datetime2 | UTC, set by the service |
| CategoryId | int, FK → Categories | Optional. **ON DELETE SET NULL** |
| AssignedToUserId | int, FK → Users | Optional. **ON DELETE SET NULL** |
| CreatedByUserId | int, FK → Users | Required. **ON DELETE NO ACTION** |

## Design decisions

1. **The entity is named `TaskItem`, the table `Tasks`.** `Task` clashes with `System.Threading.Tasks.Task` in C#.
2. **Enums are stored as strings.** `Status = 'Completed'` is readable in SQL and in reports, and adding a new enum value does not shift numeric meanings.
3. **Delete behaviour.** Deleting a category or an assigned user keeps the task and clears the link (SET NULL). Deleting a user who created tasks is blocked (NO ACTION), and SQL Server does not allow two cascade paths from `Tasks` to `Users`.
4. **Indexes.** Indexes on all three foreign keys speed up "my tasks" queries and the dashboard counts. Unique indexes on `Users.Email` and `Categories.Name` enforce business rules at the database level.
5. **Seed data:** the migration seeds only the 3 categories. Demo users (Admin + User) and sample tasks are **never** part of the migration or SQL script, and no demo password is stored in the repository. In **Development only**, the API creates them at startup (`DevelopmentDataSeeder`) using passwords each developer sets in user-secrets (`DemoData:AdminPassword`, `DemoData:UserPassword`). A Development run re-creates a missing demo account, so it must never run against a database that production uses. Production administrator accounts must be created through a private process.

## Files
- `TaskManagementDb_Schema.sql`: the full SQL script (tables, keys, indexes, seed data)
- Migration source: `Backend/TaskManagement.Infrastructure/Data/Migrations/`
