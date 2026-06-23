# Student Event Management System — Backend API

A complete ASP.NET Core Web API backend for managing student events, participant
registrations, and post-event feedback, built with a clean, layered architecture
and Entity Framework Core.

## Tech Stack

- ASP.NET Core 9.0 (Web API, controller-based routing)
- Entity Framework Core 9.0 (Code-First, Migrations)
- SQL Server (default) — easily swapped for MySQL (see below)
- Swagger / Swashbuckle for interactive API documentation

## Architecture

The solution is split into three projects to keep concerns cleanly separated
(Clean Architecture style — dependencies only point inward):

```
StudentEventManagementSystem.sln
└── src/
    ├── StudentEventManagementSystem.Core            (no external dependencies)
    │   ├── Entities/        Event, Student, Registration, Feedback
    │   ├── DTOs/             Request/response contracts + PagedResultDto
    │   ├── Interfaces/       IEventService, IStudentService, IRegistrationService, IFeedbackService
    │   └── Exceptions/       NotFoundException, ConflictException, BadRequestException
    │
    ├── StudentEventManagementSystem.Infrastructure   (depends on Core)
    │   ├── Data/             AppDbContext (EF Core), DbInitializer (dev seed data)
    │   └── Services/         EventService, StudentService, RegistrationService, FeedbackService
    │                         (implement the Core interfaces — all business logic & validation lives here)
    │
    └── StudentEventManagementSystem.API              (depends on Core + Infrastructure)
        ├── Controllers/      EventsController, StudentsController, RegistrationsController, FeedbackController
        ├── Middleware/       ExceptionHandlingMiddleware (maps exceptions -> HTTP status codes)
        └── Program.cs         DI registration, EF Core setup, Swagger, middleware pipeline
```

**Why this layering?** Controllers stay thin (HTTP concerns only — routing, status
codes, model binding). All validation and business rules (duplicate registration,
capacity checks, feedback-after-event-date, etc.) live in the Service layer, which
throws typed exceptions from `Core.Exceptions`. The `ExceptionHandlingMiddleware`
in the API layer catches those exceptions globally and converts them into proper
HTTP responses, so controllers never need repetitive try/catch blocks.

## Data Model / EF Core Relationships

```
Student (1) ───< Registration >─── (1) Event      [many-to-many join entity]
Student (1) ───< Feedback     >─── (1) Event      [many-to-many join entity]
```

| Entity        | Key fields                                                                 |
|---------------|------------------------------------------------------------------------------|
| `Student`     | StudentId, FullName, Email (unique), RollNumber (unique), Department         |
| `Event`       | EventId, Title, Description, Venue, EventDate, Capacity, Category            |
| `Registration`| RegistrationId, StudentId (FK), EventId (FK), RegisteredAt — unique on (StudentId, EventId) |
| `Feedback`    | FeedbackId, StudentId (FK), EventId (FK), Rating (1–5), Comment, SubmittedAt — unique on (StudentId, EventId) |

`Registration` is the explicit join entity that models the **Student ↔ Event
many-to-many relationship** via EF Core's `HasOne`/`WithMany` fluent configuration
in `AppDbContext.OnModelCreating`. Unique indexes prevent a student from
registering twice for the same event, or submitting feedback twice for the
same event.

## API Endpoints

| Method | Route                              | Description                                      |
|--------|-------------------------------------|---------------------------------------------------|
| GET    | `/api/events`                       | List upcoming events (paginated: `pageNumber`, `pageSize`) |
| GET    | `/api/events/{id}`                  | Get a single event                                |
| POST   | `/api/events`                       | Create a new event                                |
| PUT    | `/api/events/{id}`                  | Update an event                                   |
| DELETE | `/api/events/{id}`                  | Delete an event                                   |
| GET    | `/api/events/search?query=xyz`      | Search events by title or venue                   |
| GET    | `/api/events/filter?sort=date\|venue&venue=xyz` | Filter/sort events                    |
| GET    | `/api/students`                     | List students                                     |
| GET    | `/api/students/{id}`                | Get a single student                              |
| POST   | `/api/students`                     | Create a student record                           |
| POST   | `/api/registrations`                | Register a student for an event                  |
| GET    | `/api/registrations/event/{eventId}`| List registrations for an event                   |
| GET    | `/api/registrations/student/{id}`   | List an event registrations for a student          |
| POST   | `/api/feedback`                     | Submit feedback for a completed event             |
| GET    | `/api/feedback/event/{eventId}`     | List feedback for an event                        |

Full request/response bodies are documented in Swagger UI at runtime, and a
ready-to-run `StudentEventManagementSystem.API.http` file with sample requests
is included at the solution root (works directly in VS Code / Visual Studio / Rider).

### Validation & error handling

- Request payloads are validated with Data Annotations (`[Required]`, `[Range]`,
  `[StringLength]`, `[EmailAddress]`); invalid input returns **400** with a
  standard ASP.NET Core `ValidationProblemDetails` body.
- Business-rule violations return clean JSON error bodies via the global
  exception middleware:
  - **404 Not Found** — event/student/registration does not exist
  - **409 Conflict** — duplicate registration, duplicate feedback, event full
  - **400 Bad Request** — feedback submitted before the event date, registering
    for a past event, reducing capacity below current registrations, etc.

## Getting Started

### Prerequisites

- [.NET SDK 9.0+](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB, Express, or full SQL Server) **or** MySQL (see below)
- (Optional) `dotnet-ef` CLI tool: `dotnet tool install --global dotnet-ef`

### 1. Clone & restore

```bash
git clone <your-repo-url>
cd StudentEventManagementSystem
dotnet restore
```

### 2. Configure the connection string

Edit `src/StudentEventManagementSystem.API/appsettings.json` and update
`ConnectionStrings:DefaultConnection` to point at your database. The default
value targets SQL Server LocalDB and works out of the box on Windows with
Visual Studio installed:

```json
"DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=StudentEventManagementDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

### 3. Create the initial migration

The migration files are intentionally not pre-generated, since the EF Core
tools must run against your installed SDK/provider. From the solution root:

```bash
dotnet ef migrations add InitialCreate \
  --project src/StudentEventManagementSystem.Infrastructure \
  --startup-project src/StudentEventManagementSystem.API
```

The database is created and migrated automatically on first run (see
`Program.cs`, which calls `db.Database.Migrate()` at startup), so a separate
`dotnet ef database update` step is optional — but you can run it manually too:

```bash
dotnet ef database update \
  --project src/StudentEventManagementSystem.Infrastructure \
  --startup-project src/StudentEventManagementSystem.API
```

### 4. Run the API

```bash
dotnet run --project src/StudentEventManagementSystem.API
```

Swagger UI opens automatically (or browse to `https://localhost:7183/swagger`).
On first run, a handful of sample students/events/a registration are seeded
automatically (`DbInitializer.cs`) so you can try the endpoints immediately —
delete or comment out the `DbInitializer.Seed(db)` call in `Program.cs` if you
don't want this.

### Using MySQL instead of SQL Server

1. In `StudentEventManagementSystem.Infrastructure.csproj`, replace
   `Microsoft.EntityFrameworkCore.SqlServer` with `Pomelo.EntityFrameworkCore.MySql`.
2. In `Program.cs`, replace:
   ```csharp
   options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
   ```
   with:
   ```csharp
   options.UseMySql(
       builder.Configuration.GetConnectionString("DefaultConnection"),
       ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection")))
   ```
3. Update the connection string in `appsettings.json`, e.g.
   `"Server=localhost;Database=StudentEventManagementDb;User=root;Password=yourpassword;"`.
4. Re-run the `dotnet ef migrations add` step above so the migration matches
   the MySQL provider.

## Testing the API

- **Swagger UI** — interactive docs and "Try it out" at `/swagger` once the app is running.
- **Postman** — import the routes from the table above, or convert
  `StudentEventManagementSystem.API.http`.
- **.http file** — `StudentEventManagementSystem.API.http` at the solution root
  contains ready-to-run sample requests for every endpoint, including the
  full registration → feedback flow.

## Suggested order to exercise the full flow

1. `POST /api/students` — create a student (or use seeded students 1–3).
2. `POST /api/events` — create an event.
3. `POST /api/registrations` — register the student for the event.
4. Wait for (or seed) the event's `EventDate` to pass.
5. `POST /api/feedback` — submit a rating + comment for the now-completed event.

## Optional Enhancements (not implemented, suggested next steps)

- JWT authentication + role-based access (Admin can manage events, Student can
  only register/give feedback).
- Deploy to Azure App Service or Render (connect a managed SQL/MySQL instance
  and set `ConnectionStrings__DefaultConnection` as an environment variable).
- Rate limiting and response caching for the `search`/`filter` endpoints.

## Project Layout Recap (clean architecture)

- **Core** — plain C#, no framework dependencies: entities, DTOs, service
  interfaces, and custom exceptions. This is what makes the solution testable
  and swappable (e.g. you could re-implement Infrastructure against a NoSQL
  store without touching Core or API).
- **Infrastructure** — EF Core `DbContext`, migrations, and the concrete
  service implementations that contain all business/validation logic.
- **API** — ASP.NET Core host: controllers, DI wiring, Swagger, and the
  global exception-handling middleware.
