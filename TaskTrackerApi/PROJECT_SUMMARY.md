# Task Tracker API - Project Summary

## Block 1: Core Domain Models ✓

### BaseTask (Abstract Class)
- Properties: `Id` (Guid), `Title` (string), `CreatedAt` (DateTime), `IsCompleted` (bool)
- `Id` and `CreatedAt` are init-only (set during construction)
- Delegate: `TaskCompletedHandler`
- Event: `OnTaskCompleted` - triggered when `CompleteTask()` is called
- Location: `Models/BaseTask.cs`

### Derived Classes
1. **BugReportTask**: Adds `SeverityLevel` enum property (Low, Medium, High, Critical)
2. **FeatureRequestTask**: Adds `EstimatedHours` int property

### TaskFilterService (Static Class)
- Method: `FilterTasks(IEnumerable<BaseTask>)`
- Returns tuple with:
  - List of incomplete BugReportTask with High severity, sorted by CreatedAt (newest first)
  - Sum of EstimatedHours for all incomplete FeatureRequestTask
- Uses LINQ: `OfType<>()`, `Where()`, `OrderByDescending()`, `Sum()`

## Block 2: Web API & Architecture ✓

### TasksController
Endpoints:
- `GET /api/tasks` - retrieve all tasks
- `POST /api/tasks/bug` - create bug report
- `POST /api/tasks/feature` - create feature request
- `PUT /api/tasks/{id}/complete` - complete task (triggers event)

### FilterController
- `GET /api/filter/high-severity-bugs` - demonstrates TaskFilterService usage

### Architecture
- **Dependency Injection**: `ITaskRepository` injected into controllers
- **Repository Pattern**: `InMemoryTaskRepository` implements `ITaskRepository`
- **Separation of Concerns**: Controllers → Repositories → Models
- Event handler in repository logs completed tasks

### Modern C# Features Used
- Records for DTOs (`CreateBugRequest`, `CreateFeatureRequest`)
- Init-only properties
- Nullable reference types enabled
- Pattern matching with `OfType<T>()`
- Tuple deconstruction

## Block 3: Integration & Deployment ✓

### Integration Pattern Documentation
File: `INTEGRATION_PATTERN.txt`
- Recommends: **Asynchronous** pattern with RabbitMQ
- Reasoning: Decoupling, reliability, scalability, performance
- Alternative: HTTP/REST (synchronous, not recommended)

### Docker Configuration
**Dockerfile** (Multi-stage build):
- Stage 1: SDK image for building
- Stage 2: Lightweight ASP.NET runtime image
- Optimized for production

**docker-compose.yml**:
- Service definition for tasktracker-api
- Port mapping: 5000:8080
- Environment configuration

## Running the Project

### Local:
```bash
dotnet restore --configfile nuget.config
dotnet run
```

### Docker:
```bash
docker-compose up --build
```

Access Swagger UI at: `http://localhost:5000/swagger`

## Project Structure
```
TaskTrackerApi/
├── Controllers/
│   ├── TasksController.cs
│   └── FilterController.cs
├── Models/
│   ├── BaseTask.cs
│   ├── BugReportTask.cs
│   └── FeatureRequestTask.cs
├── Repositories/
│   ├── ITaskRepository.cs
│   └── InMemoryTaskRepository.cs
├── Services/
│   └── TaskFilterService.cs
├── Properties/
│   └── launchSettings.json
├── Program.cs
├── Dockerfile
├── docker-compose.yml
├── nuget.config
└── INTEGRATION_PATTERN.txt
```

## Key Implementation Details

1. **Encapsulation**: Id and CreatedAt use `init` accessor
2. **Events**: OnTaskCompleted event properly implemented with delegate
3. **LINQ**: Complex filtering with type checking and aggregation
4. **DI**: Singleton repository registered in Program.cs
5. **REST**: Proper HTTP verbs and status codes
6. **Docker**: Multi-stage build reduces image size significantly
