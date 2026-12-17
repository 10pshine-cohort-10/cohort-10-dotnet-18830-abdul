# Task Management System

A web-based task management system where users organize and track their tasks. It supports authentication with role-based authorization, full task CRUD, logging, global exception handling, and unit testing, backed by SQL Server.

> **10Pearls .NET Fullstack (.NET + ReactJS) project** · Developer: **Abdul Haseeb Qazi** · Final deadline: **Jan 11, 2027**

---

## 📊 Project status

| Phase | Scope | Weight | Status |
|---|---|---|---|
| **Month 1: Backend** | API, database, auth, logging, error handling, unit tests | 50% | ✅ Implemented (see [Progress Report](Progress_Report.md)) |
| **Month 2: Frontend & Quality** | React UI (6 screens), SonarQube, final testing and docs | 50% | ⏳ Planned (Dec 13 – Jan 11) |

### Assignment requirements: coverage

| Requirement (from assignment) | Status | Where |
|---|---|---|
| User registration and login | ✅ | `POST /api/auth/register`, `POST /api/auth/login` |
| Roles (Admin, User) with restricted access | ✅ | JWT role claim, `[Authorize(Roles = "Admin")]`, rules in `TaskService` |
| Create / read / update / delete tasks | ✅ | `TasksController` |
| Assign tasks to users, set priorities | ✅ | `AssignedToUserId`, `Priority` |
| Categorize tasks and add due dates | ✅ | `Categories` table, `DueDate` |
| Logging with Serilog (events, errors, user activities) | ✅ | Console + daily rolling file in `Logs/` |
| Entity Framework + SQL schema | ✅ | `AppDbContext`, migrations, [Database Design](../Database/Database_Design.md) |
| Global exception handling, logged with Serilog | ✅ | `Middleware/GlobalExceptionHandler.cs` |
| xUnit tests: controllers, services, data access | ✅ | `Tests/TaskManagement.Tests` |
| Dashboard counts (user-specific; all for admin) | ✅ API · ⏳ UI | `GET /api/dashboard/summary` |
| User profile | ✅ API · ⏳ UI | `GET /api/users/me` |
| Search and filter (optional) | ✅ API · ⏳ UI | `GET /api/tasks?status=&priority=&categoryId=&search=` |
| React.js frontend (6 screens) | ⏳ Month 2 | `Frontend/` |
| SonarQube (C# + JavaScript rules) | ⏳ Month 2 | — |
| Git branching and merging | ✅ | `main` / `develop` / `feature/*` |

---

## 🛠 Tech stack

| Layer | Technology |
|---|---|
| Backend | ASP.NET Core Web API (.NET 11), C# |
| Database | SQL Server (LocalDB), Entity Framework Core 11 |
| Authentication | JWT Bearer tokens, BCrypt password hashing |
| Logging | Serilog (console + rolling file) |
| API docs / testing UI | OpenAPI + Swagger UI |
| Testing | xUnit, Moq, EF Core InMemory |
| Frontend (Month 2) | React.js |
| Code quality (Month 2) | SonarQube |
| Version control | Git + GitHub |

---

## 🏗 Architecture

A layered (clean) architecture. Each layer has one job, and inner layers do not depend on outer ones.

```
┌───────────────────────────────────────────────────────────────┐
│  TaskManagement.API           (presentation)                  │
│  Controllers · JWT · Serilog · GlobalExceptionHandler · Swagger│
└───────────────┬───────────────────────────────┬───────────────┘
                │ uses interfaces               │
┌───────────────▼───────────────┐   ┌───────────▼───────────────┐
│  TaskManagement.Core          │◄──│ TaskManagement.Infrastructure│
│  Entities · DTOs · Interfaces │   │ AppDbContext (EF Core)     │
│  Services (business rules)    │   │ Repositories · BCrypt      │
└───────────────────────────────┘   └───────────┬───────────────┘
                                                │
                                        ┌───────▼───────┐
                                        │  SQL Server   │
                                        └───────────────┘
```

**Request flow:** `HTTP request → Controller → Service (rules) → Repository (EF Core) → SQL Server`

- **Core** has no dependency on EF Core or ASP.NET, so services can be unit-tested with mocks.
- **Infrastructure** implements Core's interfaces (`ITaskRepository`, `IPasswordHasher`, …).
- **API** wires everything together with dependency injection in `Program.cs`.

---

## 📁 Project structure

```
Complete_Project/
├── Backend/
│   ├── TaskManagement.slnx
│   ├── TaskManagement.API/
│   │   ├── Controllers/        Auth, Tasks, Dashboard, Users, Categories
│   │   ├── Middleware/         GlobalExceptionHandler
│   │   ├── Security/           JWT settings + token service
│   │   ├── Extensions/         ClaimsPrincipal → CurrentUser
│   │   ├── Program.cs          DI, auth, Serilog, pipeline
│   │   ├── appsettings.json
│   │   └── TaskManagement.API.http   24 manual test requests
│   ├── TaskManagement.Core/
│   │   ├── Entities/  Enums/  DTOs/  Interfaces/  Services/  Mappings/  Common/
│   └── TaskManagement.Infrastructure/
│       ├── Data/               AppDbContext + Migrations
│       ├── Repositories/       Task, User, Category
│       └── Security/           BCryptPasswordHasher
├── Tests/TaskManagement.Tests/ xUnit tests (services, repositories, controllers, middleware, security)
├── Database/                   SQL script + database design
├── Documentation/              Progress report, API reference
└── Frontend/                   React app (Month 2)
```

---

## 🚀 Getting started

### Prerequisites
- .NET SDK 11
- SQL Server LocalDB (installed with Visual Studio) or SQL Server Express
- EF Core CLI: `dotnet tool install --global dotnet-ef`

### Run the API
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
Then open **http://localhost:5154/swagger**.

> **LocalDB or SQL Server Express?** `appsettings.json` points to LocalDB (`(localdb)\MSSQLLocalDB`) by default, so LocalDB users need no change. If you installed **SQL Server Express** without LocalDB, run this from the `Backend` folder **before** step 4 (replace `.\SQLEXPRESS` with your instance name if it differs). The setting stays on your machine and is not committed:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.\SQLEXPRESS;Database=TaskManagementDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true" --project TaskManagement.API
```

To switch back to LocalDB later, remove that override first (otherwise the secret keeps pointing at Express):

```powershell
dotnet user-secrets remove "ConnectionStrings:DefaultConnection" --project TaskManagement.API
```

> **JWT signing key:** the key is **not** stored in `appsettings.json`. In development it lives in .NET user-secrets (outside the repository). In production, set the `Jwt__Key` environment variable. The API refuses to start without a key of at least 32 bytes.


### Demo accounts (Development only)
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

### Using Swagger with JWT
1. `POST /api/auth/login` → **Try it out** → enter a test account → **Execute**
2. Copy the `token` value from the response
3. Click **Authorize** (top right) → paste the token → **Authorize**
4. All `[Authorize]` endpoints now work

### Run the unit tests
Run from the `Backend` folder (where the steps above leave you):
```powershell
dotnet test TaskManagement.slnx
```
From the repository root, use `dotnet test Backend/TaskManagement.slnx` instead.

---

## 🔌 API endpoints

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| POST | `/api/auth/register` | Public | Sign up (role is always `User`) |
| POST | `/api/auth/login` | Public | Log in, returns a JWT |
| GET | `/api/tasks` | User | List tasks (Admin: all · User: own). Filters: `status`, `priority`, `categoryId`, `assignedToUserId`, `search` |
| GET | `/api/tasks/{id}` | User | Task detail |
| POST | `/api/tasks` | User | Create a task |
| PUT | `/api/tasks/{id}` | User | Update a task |
| DELETE | `/api/tasks/{id}` | User | Delete a task (creator or Admin) |
| GET | `/api/dashboard/summary` | User | Pending / InProgress / Completed / Overdue counts |
| GET | `/api/users/me` | User | Current user's profile |
| GET | `/api/users` | **Admin** | All users (for the assignment dropdown) |
| GET | `/api/categories` | User | Categories (for the task form) |

Full details: [Documentation/API_Reference.md](API_Reference.md)

### Role rules
| Action | Admin | User |
|---|---|---|
| View tasks | All | Assigned to them or created by them |
| Assign a task | To anyone | Only to themselves (auto-assigned if empty) |
| Update a task | Any | Only their own |
| Delete a task | Any | Only tasks they created |
| List all users | ✅ | ❌ 403 |

---

## 📝 Logging (Serilog)

- **Sinks:** console, plus a daily rolling file `Backend/TaskManagement.API/Logs/taskmanagement-YYYYMMDD.log` (14 days kept)
- **Request logging:** every HTTP request is logged with method, path, status code and duration
- **User activity:** registration, login success/failure, task create/update/delete (with user id and task id)
- **Errors:** every unhandled exception is logged with its stack trace and a `traceId`
- Configured in `appsettings.json` → `Serilog` section (no code change needed to adjust levels)

## ⚠️ Error handling

- `GlobalExceptionHandler` (ASP.NET Core `IExceptionHandler`) catches any unhandled exception, logs it, and returns a consistent [RFC 7807 ProblemDetails](https://www.rfc-editor.org/rfc/rfc7807) JSON response with a `traceId`.
- Technical details are hidden in Production (shown only in Development).
- Expected business errors are returned as ProblemDetails from the service layer: `400` validation, `401` bad credentials, `403` forbidden, `404` not found, `409` duplicate email.
- Input validation uses data annotations on DTOs (e.g. title 3–200 chars, strong password, matching confirm password).

## ✅ Testing

| Test class | Layer | What it covers |
|---|---|---|
| `TaskServiceTests` | Service | Role rules, validation, assignment, dashboard counts |
| `AuthServiceTests` | Service | Duplicate email, hashing, role, login success/failure |
| `TaskRepositoryTests` | Data access | Filters, search, visibility, includes, counts (EF InMemory) |
| `TasksControllerTests` | Controller | Status codes (200/201/204/400/403/404), current-user mapping |
| `AuthControllerTests` | Controller | 200/201/401/409 responses |
| `GlobalExceptionHandlerTests` | Middleware | 500/401/404 mapping, detail hiding in Production |
| `SecurityTests` | Security | BCrypt hashing, 72-byte password limit, malformed hashes, JWT claims |

Manual API test cases: `Backend/TaskManagement.API/TaskManagement.API.http` (TC-01 … TC-24)

---

## 🌿 Git workflow

| Branch | Purpose |
|---|---|
| `main` | Stable, submitted versions only |
| `develop` | Integration branch for completed features |
| `feature/<name>` | One branch per feature, merged into `develop` with `--no-ff` |

Feature branches so far: `feature/database-setup`, `feature/task-crud`, `feature/auth-logging-tests`

---

## 🗓 Month 1 work breakdown

Month 1 work is split into four milestones. The dated history is in [Progress_Report.md](Progress_Report.md) and in the Git commit log.

| Milestone | Deliverables | Status |
|---|---|---|
| **1. Foundation** | Layered solution (API / Core / Infrastructure), Git repo, branching strategy | ✅ |
| **2. Data layer** | Schema design, EF Core, migrations, seed data | ✅ |
| **3. Task API** | CRUD endpoints, DTO validation, filters/search, Swagger UI | ✅ |
| **4. Security & quality** | JWT auth, roles, Serilog, global exception handling, xUnit tests, dashboard and profile APIs | ✅ |

## 🗺 Roadmap: remaining 4 weeks (Dec 13, 2026 – Jan 11, 2027)

| Week | Dates | Focus |
|---|---|---|
| 1 | Dec 13 – Dec 19 | Push to GitHub, submit Month 1 · React setup (Vite, routing, API client with JWT) · Sign Up / Log In screens |
| 2 | Dec 20 – Dec 26 | Dashboard (status counts) · Task List with filters and search · Task Detail |
| 3 | Dec 27 – Jan 2 | New/Edit Task form · User Profile + Logout · role-based UI · responsive styling |
| 4 | Jan 3 – Jan 11 | SonarQube (C# + JS rules) and fixes · test coverage · optional features · final docs → **submit Jan 11** |
