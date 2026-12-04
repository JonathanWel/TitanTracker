# TitanTracker
Full-stack body & training progress tracker built with .NET 10, Entity Framework Core (SQLite), xUnit, React, TypeScript, and Tailwind CSS.
## Architecture

- **`TitanApi/`**: .NET 10 Minimal API with Clean Architecture layers (`Models`, `DTOs`, `Data`, `Services`, `Endpoints`), Dependency Injection, validation, and SQLite persistence.
- **`TitanApi.Tests/`**: Automated unit & integration tests using `xUnit` and EF Core In-Memory Database.
- **`titan-ui/`**: Responsive SPA frontend built with React, TypeScript, Vite, and Tailwind CSS.

## Run Locally

1. Backend: `cd TitanApi && dotnet run` (runs on `http://localhost:5032`)
2. Tests: `dotnet test`
3. Frontend: `cd titan-ui && npm install && npm run dev` (runs on `http://localhost:5173`)
