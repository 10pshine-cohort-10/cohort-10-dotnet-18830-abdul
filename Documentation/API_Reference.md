# API Reference: Task Management API

**Base URL (development):** `http://localhost:5154`
**Interactive docs:** `http://localhost:5154/swagger` · **OpenAPI JSON:** `/openapi/v1.json`

All request and response bodies are JSON. Enums are sent and returned as text (`"Pending"`, `"High"`, `"Admin"`).

## Authentication

Protected endpoints need this header:
```
Authorization: Bearer <token>
```
Get the token from `POST /api/auth/login` or `/register`. It expires after 60 minutes.

## Error format

Every error uses [ProblemDetails](https://www.rfc-editor.org/rfc/rfc7807):
```json
{
  "status": 404,
  "title": "Not Found",
  "detail": "Task with id 9999 not found."
}
```
Validation errors (400) also contain an `errors` object, keyed by field name. Unexpected errors (500) include a `traceId` that matches the Serilog log entry.

| Code | Meaning |
|---|---|
| 200 | OK |
| 201 | Created |
| 204 | Deleted (no body) |
| 400 | Validation failed / business rule broken |
| 401 | Missing/invalid token, or wrong email/password |
| 403 | Logged in but not allowed (role rule) |
| 404 | Not found |
| 409 | Duplicate email |
| 500 | Unexpected server error (logged) |

---

## Auth

### POST /api/auth/register
Public. Creates an account with the `User` role.
```json
{
  "fullName": "Abdul Haseeb",
  "email": "haseeb@example.com",
  "password": "Haseeb123",
  "confirmPassword": "Haseeb123"
}
```
Rules: name 2–100 chars · valid email · password at least 8 chars with a letter and a number · passwords must match.
**201** → `AuthResponse` · **400** validation · **409** email exists

### POST /api/auth/login
Public.
```json
{ "email": "admin@taskmanager.com", "password": "<your DemoData:AdminPassword>" }
```
**200** → `AuthResponse` · **401** `"Invalid email or password."`

`AuthResponse`:
```json
{
  "token": "eyJhbGciOi...",
  "expiresAt": "2026-12-12T10:00:00Z",
  "user": { "id": 1, "fullName": "System Admin", "email": "admin@taskmanager.com", "role": "Admin", "createdAt": "2026-12-01T00:00:00Z" }
}
```

---

## Tasks (token required)

### GET /api/tasks
Admin gets all tasks. A user gets the tasks assigned to them or created by them.

| Query param | Example |
|---|---|
| `status` | `Pending`, `InProgress`, `Completed` |
| `priority` | `Low`, `Medium`, `High` |
| `categoryId` | `1` |
| `assignedToUserId` | `2` |
| `search` | `react` (title or description) |

**200** → `Task[]` (newest first)

`Task`:
```json
{
  "id": 1,
  "title": "Setup project structure",
  "description": "Layered solution banana aur Git initialize karna",
  "status": "Completed",
  "priority": "High",
  "dueDate": "2026-12-13T00:00:00Z",
  "createdAt": "2026-12-01T00:00:00Z",
  "updatedAt": null,
  "categoryId": 1,
  "categoryName": "Work",
  "assignedToUserId": 2,
  "assignedToUserName": "Demo User",
  "createdByUserId": 1,
  "createdByUserName": "System Admin"
}
```

### GET /api/tasks/{id}
**200** → `Task` · **403** not your task · **404**

### POST /api/tasks
```json
{
  "title": "Write unit tests",
  "description": "optional",
  "status": "Pending",
  "priority": "High",
  "dueDate": "2026-12-30T00:00:00Z",
  "categoryId": 1,
  "assignedToUserId": 2
}
```
Rules: title 3–200 chars · description ≤ 2000 · due date not in the past · category/user must exist · non-admins can only assign to themselves (empty = self).
**201** → `Task` (with a `Location` header) · **400** · **403**

### PUT /api/tasks/{id}
Same body, rules and defaults as POST. PUT replaces the whole task, so send every field you want to keep: an omitted `status` becomes `Pending`, an omitted `priority` becomes `Medium` (the same defaults as POST), and omitted optional fields (`description`, `dueDate`, `categoryId`, `assignedToUserId`) are cleared. The only rule that differs is the due date: a **new** due date cannot be in the past, but an **unchanged** due date is accepted even if it has already passed. This lets you update an overdue task (for example, mark it `Completed`) without changing its due date.

**Assignment on PUT:** if `assignedToUserId` is omitted, an **Admin** request leaves the task **unassigned**, but a **regular user** request assigns the task **to that user**. A regular user may send the task's **current** assignee unchanged (for example, a task the admin assigned to someone else), but cannot assign it to a **new** other user (403). Clients should always send `assignedToUserId` if they want to keep the current assignee.
**200** → `Task` · **400** · **403** · **404**

### PATCH /api/tasks/{id}/status
Changes **only** the status. Every other field (title, assignee, due date, ...) stays as it is on the server, so a quick status change never overwrites someone else's edit and never reassigns the task. Allowed for anyone who can see the task (Admin, assignee or creator).
```json
{ "status": "Completed" }
```
**200** → `Task` · **400** missing/invalid status · **403** · **404**

### DELETE /api/tasks/{id}
Only the creator or an Admin. **204** · **403** · **404**

---

## Dashboard (token required)

### GET /api/dashboard/summary
```json
{
  "scope": "AllTasks",
  "totalTasks": 3,
  "pendingCount": 1,
  "inProgressCount": 1,
  "completedCount": 1,
  "overdueCount": 0
}
```
`scope` is `AllTasks` for Admin and `MyTasks` for a regular user. Overdue means the due date has passed and the task is not completed.

## Users (token required)

### GET /api/users/me
**200** → `User` (profile of the logged-in user)

### GET /api/users
**Admin only.** **200** → `User[]` · **403** for regular users

## Categories (token required)

### GET /api/categories
**200** → `[{ "id": 1, "name": "Work", "description": "..." }, ...]`
