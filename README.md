# Task Management System: Month 1 Submission

> **10Pearls .NET Fullstack (.NET + ReactJS)** · Developer: **Abdul Haseeb Qazi**
> Month 1 scope: **complete backend**, which is **50% of the full project** · Final deadline: **Jan 11, 2027**

A web-based task management system where users organize and track their tasks. This submission contains the complete Month 1 backend: an ASP.NET Core Web API with SQL Server, JWT authentication with Admin/User roles, full task CRUD, Serilog logging, global exception handling, and 53 xUnit tests.

![Month 1 progress](Documentation/images/month1-progress.png)

---

## 📋 Contents

1. [Requirements coverage](#-requirements-coverage)
2. [Architecture](#-architecture)
3. [Database](#-database)
4. [API endpoints](#-api-endpoints)
5. [Security: authentication and roles](#-security-authentication-and-roles)
6. [Logging and error handling](#-logging-and-error-handling)
7. [Testing](#-testing)
8. [Git workflow](#-git-workflow)
9. [Screenshots](#-screenshots)
10. [How to run](#-how-to-run)
11. [Month 1 work breakdown](#-month-1-work-breakdown)
12. [Roadmap: remaining 4 weeks](#-roadmap-remaining-4-weeks)
13. [Folder structure](#-folder-structure)

---

## ✅ Requirements coverage

| Assignment requirement | Status | Implementation |
|---|---|---|
| User registration and login | ✅ | `POST /api/auth/register`, `POST /api/auth/login` (JWT) |
| Roles (Admin, User) with restricted access | ✅ | Role claim in the JWT, `[Authorize(Roles = "Admin")]`, rules in `TaskService` |
| Create, read, update, delete tasks | ✅ | `TasksController` (5 endpoints) |
| Assign tasks to users, set priorities | ✅ | `AssignedToUserId`, `Priority` (Low / Medium / High) |
| Categorize tasks, add due dates | ✅ | `Categories` table, `DueDate` (cannot be in the past) |
| Serilog logging: events, errors, user activities | ✅ | Console + daily log file, request logging, activity logs |
| Entity Framework + SQL database schema | ✅ | EF Core 11, SQL Server, code-first migration, seed data |
| Global exception handling, logged with Serilog | ✅ | `GlobalExceptionHandler` → ProblemDetails JSON + log entry |
| Unit tests: controllers, services, data access | ✅ | 53 xUnit tests (Moq + EF Core InMemory) |
| Git version control with branching and merging | ✅ | `main` / `develop` / `feature/*`, `--no-ff` merges |
| Dashboard task counts (user-specific, all for admin) | ✅ API | `GET /api/dashboard/summary`. UI comes in Month 2 |
| User profile | ✅ API | `GET /api/users/me`. UI comes in Month 2 |
| Search and filter (optional feature) | ✅ API | `GET /api/tasks?status=&priority=&categoryId=&search=` |
| React.js frontend (6 screens) | ⏳ Month 2 | See the [roadmap](#-roadmap-remaining-4-weeks) |
| SonarQube (C# + JavaScript rules) | ⏳ Month 2 | Planned for week 4 |

---

## 🏗 Architecture

The backend uses a layered (clean) architecture. Each project has one responsibility, and the business rules in **Core** don't depend on the database or the web framework, so they are unit-tested with mocks.

![Layered architecture](Documentation/images/architecture.png)

| Project | Responsibility |
|---|---|
| **TaskManagement.API** | Controllers, JWT authentication, Serilog, global exception handler, Swagger |
| **TaskManagement.Core** | Entities, DTOs, interfaces, services (business rules), mappings |
| **TaskManagement.Infrastructure** | `AppDbContext` (EF Core), repositories, BCrypt password hasher |

Every request passes through the same pipeline:

![Request flow](Documentation/images/request-flow.png)

---

## 🗄 Database

Three tables in SQL Server, created by the EF Core migration `InitialCreate`:

![ER diagram](Documentation/images/er-diagram.png)

**Design decisions:**
- **Enums are stored as text** (`'Completed'`, `'High'`, `'Admin'`), so the data is readable in SQL.
- **Unique indexes** on `Users.Email` and `Categories.Name` enforce the rules at the database level.
- **No hard-coded accounts in the schema:** the migration seeds only categories; demo users are created only by a Development run (never use such a database in production).
- **Delete behaviour:** removing a category or an assigned user keeps the task and clears the link (`SET NULL`). Removing a user who created tasks is blocked (`NO ACTION`).
- **Passwords** are stored only as BCrypt hashes.

Full details: [Database/Database_Design.md](Database/Database_Design.md) · SQL script: [Database/TaskManagementDb_Schema.sql](Database/TaskManagementDb_Schema.sql)

---

## 🔌 API endpoints

| Method | Endpoint | Access | Purpose |
|---|---|---|---|
| POST | `/api/auth/register` | Public | Sign up (role is always `User`) |
| POST | `/api/auth/login` | Public | Log in, returns a JWT |
| GET | `/api/tasks` | Logged in | Task list with filters: `status`, `priority`, `categoryId`, `assignedToUserId`, `search` |
| GET | `/api/tasks/{id}` | Logged in | Task detail |
| POST | `/api/tasks` | Logged in | Create a task |
| PUT | `/api/tasks/{id}` | Logged in | Update a task |
| DELETE | `/api/tasks/{id}` | Logged in | Delete a task |
| GET | `/api/dashboard/summary` | Logged in | Pending / InProgress / Completed / Overdue counts |
| GET | `/api/users/me` | Logged in | Current user's profile |
| GET | `/api/users` | **Admin only** | All users (for the "assign to" dropdown) |
| GET | `/api/categories` | Logged in | Categories (for the task form) |

Full request/response examples: [Documentation/API_Reference.md](Documentation/API_Reference.md)

---

## 🔐 Security: authentication and roles

- **Passwords** are hashed with BCrypt (work factor 11) and never stored or returned in plain text.
- **JWT tokens** carry the user's id, name, email and role, are signed with HMAC-SHA256, and expire after 60 minutes. The signing key is kept out of source control (user-secrets / `Jwt__Key` environment variable).
- **Registration** always creates a `User`. Nobody can register as an Admin.
- **Login errors** use one generic message ("Invalid email or password."), so attackers can't tell which part was wrong.

| Action | Admin | User |
|---|---|---|
| View tasks | All tasks | Tasks assigned to them or created by them |
| Assign a task | To anyone | Only to themselves (auto-assigned if left empty) |
| Update a task | Any task | Only their own |
| Delete a task | Any task | Only tasks they created |
| List all users | ✅ | ❌ 403 Forbidden |
| Dashboard counts | All tasks | Their own tasks |

---

## 📝 Logging and error handling

**Serilog**
- Writes to the console and to a daily rolling file: `Backend/TaskManagement.API/Logs/taskmanagement-YYYYMMDD.log` (14 days kept)
- **Request logging:** every HTTP request with its method, path, status code and duration
- **User activity:** registration, successful and failed logins, task create/update/delete (with user id and task id)
- **Errors:** every unhandled exception with its stack trace and a `traceId`
- All levels and sinks are configured in `appsettings.json`, so no code change is needed

**Global exception handling**
- `GlobalExceptionHandler` (ASP.NET Core `IExceptionHandler`) catches any unhandled error, logs it, and returns a clean [ProblemDetails](https://www.rfc-editor.org/rfc/rfc7807) JSON response with a `traceId`
- Technical details are hidden in Production and shown only in Development
- Expected errors return clear status codes: `400` validation, `401` bad login or missing token, `403` not allowed, `404` not found, `409` duplicate email

---

## 🧪 Testing

**53 automated xUnit tests** across all three layers that the assignment asks for (controllers, services, data access), plus middleware and security:

| Test class | Layer | Tests | What it checks |
|---|---|---|---|
| `TaskServiceTests` | Service | 16 | Role rules, validation, assignment, dashboard counts |
| `AuthServiceTests` | Service | 5 | Duplicate email, password hashing, role, login |
| `TaskRepositoryTests` | Data access | 10 | Filters, search, visibility, related data, counts |
| `TasksControllerTests` | Controller | 9 | Status codes 200 / 201 / 204 / 400 / 403 / 404 |
| `AuthControllerTests` | Controller | 4 | 200 / 201 / 401 / 409 responses |
| `GlobalExceptionHandlerTests` | Middleware | 4 | 500 / 401 / 404 mapping, hiding details in Production |
| `SecurityTests` | Security | 5 | BCrypt hashing, 72-byte password limit, malformed hashes, JWT claims |

Run them with:
Run from the `Backend` folder (where the steps above leave you):
```powershell
dotnet test TaskManagement.slnx
```
From the repository root, use `dotnet test Backend/TaskManagement.slnx` instead.

**Latest result (Dec 17, 2026):** ✅ `total: 53, failed: 0, succeeded: 53, skipped: 0, duration: 2.6s`

**24 manual API test cases** (TC-01 … TC-24) are in [Testing/Manual_API_Tests.http](Testing/Manual_API_Tests.http). The full test plan with expected results is in [Testing/Test_Plan.md](Testing/Test_Plan.md).

---

## 🌿 Git workflow

![Git branching strategy](Documentation/images/git-branching.png)

| Branch | Purpose |
|---|---|
| `main` | Stable, submitted versions only |
| `develop` | Integration branch for finished features |
| `feature/<name>` | One branch per feature, merged into `develop` with `--no-ff` so every merge is visible in the history |

---

## 📸 Screenshots

These screenshots were taken while each milestone was being built and verified.

**Solution created, all three projects build (Milestone 1)**

![Build succeeded](Documentation/images/screenshot-build-succeeded.png)

**Database created by the EF Core migration, seed tasks queried with `sqlcmd` (Milestone 2)**

![Database seed data](Documentation/images/screenshot-database-seed-data.png)

**Feature branch merged into `develop` with `--no-ff` (Milestone 2)**

![Git branch graph](Documentation/images/screenshot-git-branch-graph.png)

**Swagger UI showing the Task CRUD endpoints (Milestone 3)**

![Swagger task endpoints](Documentation/images/screenshot-swagger-task-api.png)

> Milestone 4 adds the Auth, Dashboard, Users and Categories endpoints, plus an **Authorize** button for the JWT, to this same Swagger page.

---

## 🚀 How to run

**Requirements:** .NET SDK 11 · SQL Server LocalDB (comes with Visual Studio) · EF Core CLI (`dotnet tool install --global dotnet-ef`)

```powershell
cd Backend
dotnet restore
# 1. One-time: set your own JWT signing key (stored outside the repo in user-secrets)
dotnet user-secrets set "Jwt:Key" "$([guid]::NewGuid().ToString('N'))$([guid]::NewGuid().ToString('N'))" --project TaskManagement.API

# 2. One-time: choose your OWN demo-account passwords: 8 characters minimum and 72 UTF-8 bytes maximum
#    (72 plain English characters; Urdu letters or emoji use 2-4 bytes each). They stay in user-secrets, never in the repo.
#    Skip this if you do not want demo accounts; then register your own user via /api/auth/register.
dotnet user-secrets set "DemoData:AdminPassword" "<choose an admin password>" --project TaskManagement.API
dotnet user-secrets set "DemoData:UserPassword" "<choose a user password>" --project TaskManagement.API

# 3. SQL Server Express only: run the command in the "LocalDB or SQL Server Express?" note below (LocalDB users skip it)

# 4. Create the database (Development environment so user-secrets are loaded)
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet ef database update --project TaskManagement.Infrastructure --startup-project TaskManagement.API

# 5. Run the API
dotnet run --project TaskManagement.API --launch-profile http
```

Open **http://localhost:5154/swagger**

> **LocalDB or SQL Server Express?** `appsettings.json` points to LocalDB (`(localdb)\MSSQLLocalDB`) by default, so LocalDB users need no change. If you installed **SQL Server Express** without LocalDB, run this from the `Backend` folder **before** step 4 (replace `.\SQLEXPRESS` with your instance name if it differs). The setting stays on your machine and is not committed:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.\SQLEXPRESS;Database=TaskManagementDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true" --project TaskManagement.API
```

To switch back to LocalDB later, remove that override first (otherwise the secret keeps pointing at Express):

```powershell
dotnet user-secrets remove "ConnectionStrings:DefaultConnection" --project TaskManagement.API
```

> **JWT signing key:** the key is **not** stored in `appsettings.json`. In development it lives in .NET user-secrets (outside the repository). In production, set the `Jwt__Key` environment variable. The API refuses to start without a key of at least 32 bytes.


| Role | Email | Password |
|---|---|---|
| Admin | `admin@taskmanager.com` | the value you set in `DemoData:AdminPassword` |
| User | `user@taskmanager.com` | the value you set in `DemoData:UserPassword` |

> **Changing a demo password later:** the password is only read when the account is **created**. If the demo accounts already exist in your local database, setting a new `DemoData` value does **not** change them: the old password keeps working and the new one fails. To reset them safely on your **local development database only** (this deletes all its data), run from the `Backend` folder:
>
> ```powershell
> $env:ASPNETCORE_ENVIRONMENT = "Development"
> dotnet ef database drop --force --project TaskManagement.Infrastructure --startup-project TaskManagement.API
> dotnet ef database update --project TaskManagement.Infrastructure --startup-project TaskManagement.API
> ```
>
> The next `dotnet run` re-creates the demo accounts with the current `DemoData` passwords. Otherwise, keep using the password the accounts were created with.


> **Demo accounts are for local development only.** They are created only when the API starts with `ASPNETCORE_ENVIRONMENT=Development` **and** you have set the `DemoData` passwords in user-secrets. No password is stored in the repository. Each Development run re-creates a demo account if it is missing, so:
> - **Never run the API in Development against a database that production uses**, for as long as production uses it. Deleting the demo accounts once does not help: the next Development run creates them again.
> - Production must use its own database, with administrator accounts created through a private process.

**Testing protected endpoints in Swagger:**
1. `POST /api/auth/login` → **Try it out** → enter a test account → **Execute**
2. Copy the `token` from the response
3. Click **Authorize** (top right), paste the token, then click **Authorize**
4. Every protected endpoint now works with that user's role

---

## 🗓 Month 1 work breakdown

Month 1 is split into four milestones. Each is weighted by the assignment requirement it covers, not by the number of features:

| Milestone | Deliverables | Weight | Status |
|---|---|---|---|
| **1. Foundation** | Layered solution (API / Core / Infrastructure), Git repository, branching strategy | 10% | ✅ |
| **2. Data layer** | Schema design, EF Core `AppDbContext`, migration, seed data | 20% | ✅ |
| **3. Task API** | CRUD endpoints, DTO validation, filters and search, Swagger UI | 20% | ✅ |
| **4. Security and quality** | Register/login with JWT, roles, Serilog, global exception handling, 53 xUnit tests, dashboard and profile APIs | 50% | ✅ |
| | **Month 1 total** | **100%** | **= 50% of the full project** |

The dated history is in the [Progress Report](Documentation/Progress_Report.md) and in the Git commit log.

---

## 🗺 Roadmap: remaining 4 weeks

![Roadmap](Documentation/images/roadmap.png)

| Week | Dates | Deliverables |
|---|---|---|
| 1 | Dec 13 – 19 | Submit Month 1 · React setup (Vite, React Router, Axios with JWT) · **Sign Up / Log In** screens |
| 2 | Dec 20 – 26 | **Dashboard** with status counts · **Task List** with filters and search · **Task Detail** |
| 3 | Dec 27 – Jan 2 | **New / Edit Task** form · **User Profile** + Logout · role-based UI · responsive layout |
| 4 | Jan 3 – 11 | **SonarQube** with C# and JavaScript rules, fix issues · test coverage · final docs · **submit Jan 11** |

---

## 📁 Folder structure

```
Month_1_50_Percent_Submission/
├── README.md                      ← this file
├── Backend/
│   ├── TaskManagement.slnx
│   ├── TaskManagement.API/        Controllers · Middleware · Security · Program.cs · appsettings.json
│   ├── TaskManagement.Core/       Entities · Enums · DTOs · Interfaces · Services · Mappings
│   └── TaskManagement.Infrastructure/  Data (AppDbContext + Migrations) · Repositories · Security
├── Testing/
│   ├── TaskManagement.Tests/      53 xUnit tests
│   ├── Test_Plan.md               test plan and results sheet
│   ├── Manual_API_Tests.http      24 manual API requests
│   └── Screenshots/
├── Database/
│   ├── Database_Design.md
│   └── TaskManagementDb_Schema.sql
├── Documentation/
│   ├── Progress_Report.md         Month 1 report and plan
│   ├── API_Reference.md
│   ├── Project_README.md
│   └── images/                    diagrams and screenshots used in this README
└── Frontend/
    └── README.md                  React plan (Month 2)
```
