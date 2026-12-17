# Month 1 Progress Report: Task Management System

**Developer:** Abdul Haseeb Qazi
**Program:** 10Pearls .NET Fullstack (.NET + ReactJS)
**Report date:** December 12, 2026
**Final project deadline:** January 11, 2027

---

## 1. Summary

The Month 1 backend has been implemented. It is the first half of the project (about 50% of the total scope).

The backend is a layered ASP.NET Core Web API with SQL Server and EF Core, JWT authentication with Admin/User roles, full task CRUD with assignment, priorities, categories and due dates, Serilog logging, global exception handling, and an xUnit test suite covering services, data access, controllers and middleware.

**Honest status note:** Month 1 work was not submitted on time. Recovery started on **December 12, 2026**, with a plan to deliver the full project by the original deadline. The Git commit history shows the real dates of all work.

---

## 2. Month 1 scope and weighting

Month 1 is weighted by assignment requirement, not by number of features:

| # | Deliverable | Weight | Status |
|---|---|---|---|
| M1.1 | Solution structure, layered architecture, Git and branching | 10% | ✅ |
| M1.2 | Database schema, EF Core, migrations, seed data | 20% | ✅ |
| M1.3 | Task CRUD API (assign, priority, category, due date), validation, Swagger | 20% | ✅ |
| M1.4 | Authentication (register/login), JWT, role-based authorization | 20% | ✅ |
| M1.5 | Serilog logging (requests, user activity, errors) | 10% | ✅ |
| M1.6 | Global exception handling with ProblemDetails, logged with Serilog | 10% | ✅ |
| M1.7 | xUnit tests: controllers, services, data access | 10% | ✅ |
| | **Month 1 total** | **100%** | **= ~50% of the whole project** |

Extra backend work done early, for the Month 2 screens: dashboard counts API, user profile API, categories API, search and filter, CORS for the React app.

---

## 3. Work breakdown: four milestones

### Milestone 1: Foundation
- Created `TaskManagement.slnx` with three projects: **API** (presentation), **Core** (domain and business rules), **Infrastructure** (data access)
- Initialized Git, added `.gitignore`, set up `main` / `develop` / `feature/*` branching
- Removed template sample code

### Milestone 2: Data layer
- Designed the `Users`, `Tasks` and `Categories` tables with relationships, constraints and indexes ([Database Design](../Database/Database_Design.md))
- Implemented `AppDbContext` with the Fluent API (max lengths, unique email, enum-to-string conversion, delete behaviours)
- Created and applied the `InitialCreate` migration to SQL Server LocalDB
- Seeded 2 users (Admin, User), 3 categories and 3 sample tasks
- **Verified:** tables and seed rows queried with `sqlcmd`

### Milestone 3: Task API
- Repository pattern (`ITaskRepository` → `TaskRepository`) and service layer (`TaskService`)
- DTOs separate the API contract from entities (`CreateTaskDto`, `UpdateTaskDto`, `TaskResponseDto`, `TaskFilterDto`)
- Validation: data annotations, plus business rules (category/user must exist, due date not in the past)
- Endpoints: `GET/POST /api/tasks`, `GET/PUT/DELETE /api/tasks/{id}` with correct status codes
- Filters: status, priority, category, assignee, and text search
- Swagger UI at `/swagger`
- **Verified:** Swagger UI loads all endpoints

### Milestone 4: Security and quality
- **Auth:** register (always `User` role, BCrypt hash, duplicate email → 409) and login (JWT with id, name, email and role claims; 60-minute expiry)
- **Authorization:** all task endpoints require a token; role rules in `TaskService` (users see/edit only their tasks, only admins assign to others, only the creator or an admin can delete); `GET /api/users` is Admin-only
- **Serilog:** console and daily rolling file, request logging, user-activity logs (login, register, task changes), configuration in `appsettings.json`
- **Global exception handling:** `IExceptionHandler` returns ProblemDetails with a `traceId`, hides details in Production, logs every error
- **Unit tests (xUnit + Moq + EF InMemory):** 7 test classes covering services, repositories, controllers, middleware and security
- **Swagger "Authorize" button** for testing with JWT

---

## 4. Progress log (real dates)

| Date | Work | Commit / branch |
|---|---|---|
| Dec 12, 2026 | Milestone 1: solution + Git | `main` · `4b9099d` |
| Dec 12, 2026 | Milestone 2: database schema, migration, seed data | `feature/database-setup` · `120509f` → merged to `develop` (`6a27cac`) |
| Dec 12, 2026 | Milestone 3: Task CRUD API + Swagger | `feature/task-crud` |
| Dec 12, 2026 | Milestone 4: JWT auth, roles, Serilog, exception handling, xUnit tests, dashboard/profile APIs, documentation | `feature/auth-logging-tests` |
| Dec 17, 2026 | CodeRabbit review: all 19 findings fixed (8 major, 11 minor): JWT key moved to user-secrets, demo accounts made Development-only, async Serilog sinks, null guards, input validation, one-query dashboard counts, docs. 53/53 tests pass | `feature/month1-backend` (PR #1) |

---

## 5. How to verify

1. `dotnet ef database update …` then `dotnet run …` (see the [README](../README.md#-how-to-run))
2. Swagger at `http://localhost:5154/swagger`: log in as `admin@taskmanager.com` with the demo password you set in user-secrets (`DemoData:AdminPassword`, see the README), then click **Authorize**. If the account already existed before you changed that secret, its **original** password still applies; to use the new one, recreate the local database as described in the README ("Changing a demo password later")
3. Run the manual test cases in `TaskManagement.API.http` (TC-01 … TC-24)
4. `dotnet test Backend/TaskManagement.slnx`: all unit tests should pass
5. Check `Backend/TaskManagement.API/Logs/` for the Serilog log file

---

## 6. Remaining work and plan (Dec 13, 2026 – Jan 11, 2027)

| Week | Dates | Deliverables |
|---|---|---|
| 1 | Dec 13 – 19 | Push to GitHub, Month 1 submission · React project setup (Vite, React Router, Axios client with JWT interceptor, auth context) · **Sign Up / Log In** screens with redirect to the dashboard |
| 2 | Dec 20 – 26 | **Dashboard** (Completed / InProgress / Pending counts) · **Task List** with filters, search and detail links · **Task Detail** |
| 3 | Dec 27 – Jan 2 | **New/Edit Task** form (category and assignee dropdowns) · **User Profile** + Logout · role-based UI · error messages · responsive layout |
| 4 | Jan 3 – 11 | **SonarQube** setup with C# and JavaScript rules, fix reported issues · raise test coverage · optional features (SignalR / export) if time allows · final documentation and demo · **final submission Jan 11** |

### Risks
| Risk | Mitigation |
|---|---|
| React is new to me | Build screens in order of dependency (auth first); reuse API DTO shapes |
| SonarQube setup time | Start in Week 4 at the latest, run the scanner early with default rules |
| Holiday period (late Dec) | Week 3 carries a smaller load; buffer days in Week 4 |
