# Test Plan & Results: Task Management API (Month 1)

**Run by:** Abdul Haseeb Qazi · **Environment:** Windows, .NET 11, SQL Server LocalDB

> **How to fill in this report:** run each test, then write the actual result in the **Actual** column (✅ Pass / ❌ Fail) and save a screenshot under `Testing/Screenshots/` with the test ID as the file name (e.g. `TC-16.png`).

---

## Part A: Automated unit tests (xUnit)

**Command:** `dotnet test Backend/TaskManagement.slnx`

| Test class | Layer | Tests |
|---|---|---|
| TaskServiceTests | Service (business rules) | 21 |
| AuthServiceTests | Service (auth) | 5 |
| TaskRepositoryTests | Data access (EF Core InMemory) | 13 |
| TasksControllerTests | Controller | 10 |
| AuthControllerTests | Controller | 4 |
| GlobalExceptionHandlerTests | Middleware | 4 |
| SecurityTests | BCrypt + JWT | 5 |
| **Total** | | **62** |

**Result (Month 1):** ✅ Passed: **53 / 53** · Failed: 0 · Skipped: 0 · Duration: 2.6 s · Date run: Dec 17, 2026 (after the CodeRabbit review fixes)

**Result (Month 2, after adding `PATCH /api/tasks/{id}/status` and the keep-assignee rule):** Passed: ___ / 62 · Date run: ___
*(Paste a screenshot of the `dotnet test` summary: `Testing/Screenshots/unit-tests.png`)*

---

## Part B: Manual API tests

Requests are in `Backend/TaskManagement.API/TaskManagement.API.http`. They can also be run in Swagger.

| ID | Area | Scenario | Expected | Actual |
|---|---|---|---|---|
| TC-01 | Auth | Admin login with correct password | 200 + token, role `Admin` | |
| TC-02 | Auth | User login with correct password | 200 + token, role `User` | |
| TC-03 | Auth | Login with wrong password | 401 "Invalid email or password." | |
| TC-04 | Auth | Register with a new email | 201 + token, role `User` | |
| TC-05 | Auth | Register with an existing email | 409 Conflict | |
| TC-06 | Auth | Register with a weak password and mismatched confirm | 400 with field errors | |
| TC-07 | Authorization | GET tasks without a token | 401 | |
| TC-08 | Authorization | User calls GET /api/users (Admin-only) | 403 | |
| TC-09 | Authorization | Admin calls GET /api/users | 200, list of users | |
| TC-10 | Profile | GET /api/users/me | 200, own profile | |
| TC-11 | Tasks | Admin lists tasks | 200, all tasks | |
| TC-12 | Tasks | User lists tasks | 200, only own tasks | |
| TC-13 | Tasks | Filter `status=Pending` + `search=react` | 200, matching tasks only | |
| TC-14 | Tasks | Get task 1 | 200, includes `categoryName` | |
| TC-15 | Tasks | Get task 9999 | 404 | |
| TC-16 | Tasks | Admin creates a task and assigns it to the user | 201 + `Location` header | |
| TC-17 | Validation | Create with an empty title | 400 "Title zaroori hai." | |
| TC-18 | Validation | Create with a past due date | 400 "Due date cannot be in the past." | |
| TC-19 | Roles | User assigns a task to the admin | 403 | |
| TC-20 | Tasks | User updates their assigned task to Completed | 200, status `Completed` | |
| TC-21 | Roles | User deletes a task created by the admin | 403 | |
| TC-22 | Tasks | Admin deletes the task | 204 | |
| TC-23 | Dashboard | Summary as Admin and as User | 200, scope `AllTasks` / `MyTasks` | |
| TC-24 | Categories | List categories | 200, 3 categories | |
| TC-25 | Tasks | The user creates a task, the admin reassigns it to another user, then the user (still its creator) sends `PATCH /api/tasks/{id}/status` with `Completed` | 200, status `Completed`, assignee unchanged | |
| TC-26 | Validation | `PATCH /api/tasks/{id}/status` with no request body at all | 400, `errors[""]` contains "A non-empty request body is required." | |
| TC-27 | Validation | `PATCH /api/tasks/{id}/status` with body `{}` | 400, `errors["Status"]` contains "Status is required." | |

---

## Part C: Logging & error handling checks

| ID | Check | Expected | Actual |
|---|---|---|---|
| LG-01 | Run the API and make a few requests | `Logs/taskmanagement-YYYYMMDD.log` is created with request lines | |
| LG-02 | Failed login (TC-03) | Warning "Failed login attempt for …" in the log | |
| LG-03 | Create a task (TC-16) | "User 1 created task …" in the log | |
| EH-01 | Any error response | JSON ProblemDetails (status, title, detail), no stack trace in the response | |
