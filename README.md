# Task Manager — Full Stack App

A task management web application built with **.NET 8**, **React + Vite**, **SQL Server**, **Redux Toolkit**, and **RabbitMQ**.

---

## Architecture

```
SuperComAssignment/
├── Shared/         .NET class library — EF models (TaskItem, Tag, TaskTag) + AppDbContext
├── backend/        .NET 8 Web API — REST controllers, DTOs, Data Annotations validation
├── backend.Tests/  xUnit test project — controller unit tests (15 tests)
├── frontend/       React + Vite + TypeScript — Redux Toolkit (RTK Query), react-hook-form + zod
└── worker/         .NET 8 Worker Service — RabbitMQ publisher (overdue check) + consumer (logging)
```

---

## Prerequisites

| Tool | Version |
|------|---------|
| .NET SDK | 8.0+ |
| Node.js | 18+ |
| Docker Desktop | SQL Server + RabbitMQ |

Install the EF Core CLI tool (one-time):
```bash
dotnet tool install --global dotnet-ef
```

---

## Quick Start (recommended)

**Step 1 — Start SQL Server & RabbitMQ with Docker Compose:**
```bash
docker-compose up -d
```
Wait ~15 seconds for SQL Server to initialise.

**Step 2 — Apply database migrations:**
```bash
cd backend
dotnet ef database update --project ../Shared/Shared.csproj --startup-project .
```

**Step 3 — Start the backend API:**
```bash
cd backend
dotnet run
```
- API: `http://localhost:5000`
- Swagger UI: `http://localhost:5000/swagger`

**Step 4 — Start the frontend:**
```bash
cd frontend
npm install
npm run dev
```
- App: `http://localhost:5173`

**Step 5 — Start the Worker Service (requires RabbitMQ running):**
```bash
cd worker
dotnet run
```

---

## Database Connection

| Field | Value |
|-------|-------|
| Host | `127.0.0.1` |
| Port | `1433` |
| Auth | SQL Server Auth |
| User | `sa` |
| Password | `YourStrong!Passw0rd` |
| Database | `TaskManagerDb` |

RabbitMQ Management UI: `http://localhost:15672` (guest / guest)

---

## Running Tests

### Backend (xUnit — 15 tests)
```bash
cd backend.Tests
dotnet test -c Release
```

### Frontend (Vitest — 15 tests)
```bash
cd frontend
npm test
```

---

## API Reference

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/tasks` | List all tasks (with tags) |
| GET | `/api/tasks/{id}` | Get task by ID |
| POST | `/api/tasks` | Create task |
| PUT | `/api/tasks/{id}` | Update task |
| DELETE | `/api/tasks/{id}` | Delete task |
| GET | `/api/tags` | List all tags |
| POST | `/api/tags` | Create tag |

Full interactive docs: `http://localhost:5000/swagger`

---

## Data Model

```
TaskItem
  Id, Title (req, max 200), Description (opt, max 2000)
  DueDate (req), Priority (Low | Medium | High | Critical)
  FullName (req, max 150), Telephone (req), Email (req)
  ↕ N:N ↕
Tag
  Id, Name (unique, max 100)
```

Junction table: `TaskTags (TaskId, TagId)` — composite PK, cascade delete on both sides.

---

## Validation

**Backend** (Data Annotations on request DTOs — enforced by `[ApiController]`):
- `Title`: `[Required]`, `[MaxLength(200)]`
- `Description`: `[MaxLength(2000)]`
- `DueDate`: `[Required]`
- `Priority`: `[EnumDataType(typeof(Priority))]`
- `FullName`: `[Required]`, `[MaxLength(150)]`
- `Telephone`: `[Required]`, `[Phone]`
- `Email`: `[Required]`, `[EmailAddress]`

**Frontend** (Zod schema + react-hook-form — inline error messages):
- Same rules mirrored client-side; form cannot submit with invalid data.

---

## SQL Query — Tasks with at least two tags

Returns all tasks that have **two or more tags**, including tag names, sorted by number of tags descending.

```sql
SELECT
    t.Id,
    t.Title,
    t.Priority,
    t.DueDate,
    t.FullName,
    COUNT(tt.TagId)                        AS TagCount,
    STRING_AGG(tg.Name, ', ')
        WITHIN GROUP (ORDER BY tg.Name)    AS TagNames
FROM Tasks t
INNER JOIN TaskTags tt ON tt.TaskId = t.Id
INNER JOIN Tags tg     ON tg.Id     = tt.TagId
GROUP BY t.Id, t.Title, t.Priority, t.DueDate, t.FullName
HAVING COUNT(tt.TagId) >= 2
ORDER BY TagCount DESC;
```

---

## Worker Service — How it works

The `worker/` project runs two background services concurrently:

| Service | Behaviour |
|---------|-----------|
| `ReminderPublisherWorker` | Every 60 s: queries DB for tasks where `DueDate < UtcNow`; publishes `{id, title}` JSON to the `task.reminders` RabbitMQ queue |
| `ReminderConsumerWorker` | Subscribes to `task.reminders`; on each message logs: `Hi your Task is due {Task <title>}`; acks after processing |

**Concurrency**: `BasicQos(prefetchCount: 1)` ensures messages are processed one at a time. Messages are only acked after successful processing, so no message is lost on failure.

---

## Key Implementation Notes

- **Shared library**: Models and `AppDbContext` live in `Shared/` — referenced by both `backend/` and `worker/` to avoid duplication.
- **Tag N:N**: Managed through the explicit `TaskTag` junction entity with composite primary key. Tags can be created inline from the React multi-select (`react-select` Creatable).
- **State management**: RTK Query (Redux Toolkit) manages all API state — caching, loading/error flags, and automatic cache invalidation on mutations — with no manual reducer code needed.
- **Error handling**: Global `UseExceptionHandler` middleware in the backend returns a safe JSON error response and logs the exception server-side.
- **Testing**: 15 backend unit tests (xUnit + EF InMemory) covering all CRUD paths; 15 frontend component tests (Vitest + React Testing Library) covering rendering, filtering, and user interactions.
