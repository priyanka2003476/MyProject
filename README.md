HRMS (Human Resources Management System)

Purpose

This repository implements a simple Human Resources Management System (HRMS) built with a backend HTTP API and a Blazor front-end. The project provides CRUD operations for employee records and demonstrates a layered architecture suitable for small-to-medium HR applications and samples.

Project layout

- `HRMS.API` — Minimal Web API (endpoints implemented in `HRMS.API\Endpoints\EmployeeEndpoints.cs`) exposing employee CRUD operations.
- `HRMS.BlazorUI1` — Blazor WebAssembly / Blazor Server UI (depending on configuration) that consumes the API and offers list, create, edit, and detail views for employees.
- `HRMS.Application` — Application layer with DTOs, commands, queries and handlers implementing business logic.
- `HRMS.Infrastructure` — Data access layer with EF Core `HrmsDbContext`, entities and repository implementations.

Tech stack

- .NET 10
- C# 14
- ASP.NET Core Minimal APIs for the backend
- Blazor for the UI
- Entity Framework Core for data access

Key features

- RESTful API endpoints for employees (GET by id, POST, PUT, DELETE)
- Layered architecture (API → Application → Infrastructure)
- DTOs and command/query/handler pattern for clear separation of concerns
- Simple repository abstraction (`IEmployeeRepository`) and EF Core implementation

Running locally

1. Restore packages and build the solution: `dotnet restore` and `dotnet build` (or use Visual Studio 2026).
2. Update the connection string in `HRMS.API\appsettings.json` to point to your database.
3. Apply EF Core migrations (if present) or ensure the database exists.
4. Run the API project (`HRMS.API`) and the Blazor UI project (`HRMS.BlazorUI1`).

API usage

- Employee endpoints are defined under `/api/employees`.
- See `HRMS.API\HRMS.API.http` (if present) for example HTTP requests.

Contributing

Contributions are welcome. Please open issues for bugs or feature requests and submit pull requests for fixes.

License

Specify your license here.
