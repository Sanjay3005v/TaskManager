# TaskManager

An ASP.NET Core Web API (.NET 8) for managing tasks and user authentication, backed by Entity Framework Core (SQL Server) and accompanied by an NUnit unit test project.

## Tech Stack & Dependencies

- **Framework:** .NET 8 (`net8.0`), ASP.NET Core Web API
- **ORM & Database:** Entity Framework Core 8.0 (`Microsoft.EntityFrameworkCore`, `Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Tools`) with SQL Server (`LocalDB`)
- **Authentication & Security:** JWT Bearer authentication (`Microsoft.AspNetCore.Authentication.JwtBearer`, `System.IdentityModel.Tokens.Jwt`) and password hashing with `BCrypt.Net-Next`
- **API Documentation:** Swagger / OpenAPI (`Microsoft.AspNetCore.OpenApi`, `Swashbuckle.AspNetCore`)
- **Testing:** NUnit (`NUnit`, `NUnit3TestAdapter`, `NUnit.Analyzers`), `Moq`, `Microsoft.NET.Test.Sdk`, `coverlet.collector`

## Project Structure

```text
TaskManager.slnx
├── TaskManager/
│   ├── Controllers/
│   │   ├── AuthController.cs              # Register and login endpoints (/api/auth)
│   │   ├── TasksController.cs             # Task CRUD endpoints (/api/tasks)
│   │   └── WeatherForecastController.cs   # Default template endpoint (/WeatherForecast)
│   ├── DTOs/
│   │   ├── AuthResponseDto.cs
│   │   ├── CreateTaskDto.cs
│   │   ├── LoginDto.cs
│   │   ├── RegisterDto.cs
│   │   └── UpdateTaskDto.cs
│   ├── Data/
│   │   └── AppDbContext.cs                # EF Core DbContext (Tasks, Users, seeded user)
│   ├── Migrations/                        # EF Core migrations (InitialDb)
│   ├── Models/
│   │   ├── Task.cs                        # Task entity, Priority & Status enums
│   │   └── User.cs                        # User entity
│   ├── Properties/
│   │   └── launchSettings.json            # HTTP (5187) and HTTPS (7237) profiles
│   ├── Services/
│   │   ├── AuthService.cs / IAuthService.cs
│   │   ├── JwtService.cs
│   │   └── TaskServices.cs / ITaskService.cs
│   ├── Program.cs                         # DI, JWT auth, Swagger, and middleware setup
│   ├── TaskManager.csproj
│   ├── TaskManager.http
│   ├── appsettings.json                   # ConnectionStrings and JwtSettings
│   └── appsettings.Development.json
└── TaskManagerTests/
    ├── TaskManagerTests.csproj
    ├── TaskTests.cs                       # Unit tests for TasksController
    └── UnitTest1.cs                       # Unit tests for AuthController
```

## API Endpoints

### Authentication (`api/auth`)

| Method | Route | Description |
| --- | --- | --- |
| `POST` | `/api/auth/register` | Register a new user (`Username`, `Password`) |
| `POST` | `/api/auth/login` | Authenticate user and receive a JWT token (`Token`, `Username`) |

### Tasks (`api/tasks`)

| Method | Route | Description |
| --- | --- | --- |
| `GET` | `/api/tasks` | Retrieve all tasks |
| `GET` | `/api/tasks/{id}` | Retrieve a task by ID |
| `POST` | `/api/tasks` | Create a new task (`Title`, `Description`, `DueDate`, `Priority`, `Status`) |
| `PUT` | `/api/tasks/{id}` | Update an existing task by ID |
| `DELETE` | `/api/tasks/{id}` | Delete a task by ID |

- **`Priority` values:** `Low`, `Medium`, `High`
- **`Status` values:** `Pending`, `InProgress`, `Completed`

## Configuration

Configuration values are defined in `TaskManager/appsettings.json`:

- **`ConnectionStrings:connectionstring`**: Configured for SQL Server LocalDB (`Server=(localdb)\MSSQLLocalDB;Database=TaskManagerDb;Trusted_Connection=True;TrustServerCertificate=True;`).
- **`JwtSettings`**: Configures `Secret`, `Issuer`, and `Audience` used for signing and validating JWT tokens (60-minute expiration).

`AppDbContext` also seeds a default user (`Username`: `User1`) in `OnModelCreating`.

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server / SQL Server Express LocalDB

### Database Migration

Apply the Entity Framework Core migrations in `TaskManager/Migrations` to create `TaskManagerDb`:

```bash
dotnet ef database update --project TaskManager
```

### Run the API

```bash
dotnet run --project TaskManager
```

By default (from `TaskManager/Properties/launchSettings.json`), the app listens on:
- HTTP: `http://localhost:5187`
- HTTPS: `https://localhost:7237` (with `http://localhost:5187`)

In the `Development` environment, Swagger UI is available at `/swagger`.

### Run Tests

```bash
dotnet test TaskManagerTests/TaskManagerTests.csproj
```
