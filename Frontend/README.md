# Frontend (React.js): Month 2

The React app is planned for **Dec 13, 2026 – Jan 2, 2027** (see the roadmap in the main README).

## Planned screens (from the assignment)
| Screen | Backend API (ready now) |
|---|---|
| Sign Up / Log In | `POST /api/auth/register`, `POST /api/auth/login` |
| Dashboard (Completed / InProgress / Pending counts) | `GET /api/dashboard/summary` |
| Task List (filters, detail link, "New Task" button) | `GET /api/tasks?status=&priority=&categoryId=&search=` |
| Task Detail | `GET /api/tasks/{id}` |
| New / Edit Task | `POST /api/tasks`, `PUT /api/tasks/{id}`, `GET /api/categories`, `GET /api/users` (Admin) |
| User Profile + Logout | `GET /api/users/me` |

## Planned setup
- Vite + React, React Router
- Axios client that adds the `Authorization: Bearer <token>` header
- The API already allows CORS from `http://localhost:5173` (Vite) and `http://localhost:3000`
