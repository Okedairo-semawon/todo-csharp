# Todo API

A RESTful Todo List API built with ASP.NET Core 8, Entity Framework Core, and SQLite.

## Tech Stack
- ASP.NET Core 8 Web API
- Entity Framework Core (SQLite)
- Swagger / OpenAPI
- Repository Pattern + Dependency Injection

## Endpoints
| Method | Route | Description |
|--------|-------|-------------|
| GET | /api/todos | Get all todos |
| GET | /api/todos/{id} | Get todo by ID |
| POST | /api/todos | Create a todo |
| PUT | /api/todos/{id} | Update a todo |
| DELETE | /api/todos/{id} | Delete a todo |

## Run Locally
```bash
git clone https://github.com/YOUR_USERNAME/todo-api.git
cd todo-api
dotnet run
```

Open `https://localhost:5001/swagger` to explore the API.