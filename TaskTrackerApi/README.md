# Task Tracker API

A microservice for managing tasks (bugs and feature requests) built with ASP.NET Core 8.0.

## Features

- Abstract base class with inheritance (BaseTask → BugReportTask, FeatureRequestTask)
- Event-driven architecture with delegates
- LINQ-based filtering service
- Dependency Injection pattern
- RESTful API with Swagger documentation
- Docker support with multi-stage builds

## Running the Application

### Local Development
```bash
dotnet restore --configfile nuget.config
dotnet run
```

### Docker
```bash
docker-compose up --build
```

The API will be available at `http://localhost:5000`

## API Endpoints

- `GET /api/tasks` - Get all tasks
- `POST /api/tasks/bug` - Create a bug report
- `POST /api/tasks/feature` - Create a feature request
- `PUT /api/tasks/{id}/complete` - Mark task as completed

## Example Requests

Create a bug:
```json
POST /api/tasks/bug
{
  "title": "Login button not working",
  "severityLevel": 2
}
```

Create a feature:
```json
POST /api/tasks/feature
{
  "title": "Add dark mode",
  "estimatedHours": 8
}
```

## Architecture

- Controllers: Handle HTTP requests
- Repositories: Data access layer with in-memory storage
- Services: Business logic (filtering, etc.)
- Models: Domain entities with inheritance and events
