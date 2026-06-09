# Chapter 20: Building a Web API

You've learned the language. Now put it together: a **Web API** that accepts HTTP requests, processes business logic, and returns JSON. **ASP.NET Core** is the modern, cross-platform framework for this.

## Create a project

```bash
dotnet new webapi -n TodoApi
cd TodoApi
dotnet run
```

Open `https://localhost:5xxx/swagger` to see the auto-generated OpenAPI UI.

## Minimal API structure

`Program.cs` is the entry point:

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/hello", () => "Hello, World!");

app.Run();
```

## A Todo API

### Model

```csharp
public record Todo(int Id, string Title, bool IsComplete);
```

### In-memory store

```csharp
var todos = new List<Todo>();
int nextId = 1;
```

### Endpoints

```csharp
app.MapGet("/todos", () => todos);

app.MapGet("/todos/{id}", (int id) =>
    todos.FirstOrDefault(t => t.Id == id) is Todo todo
        ? Results.Ok(todo)
        : Results.NotFound());

app.MapPost("/todos", (CreateTodoRequest request) =>
{
    var todo = new Todo(nextId++, request.Title, false);
    todos.Add(todo);
    return Results.Created($"/todos/{todo.Id}", todo);
});

app.MapPut("/todos/{id}", (int id, UpdateTodoRequest request) =>
{
    int index = todos.FindIndex(t => t.Id == id);
    if (index < 0) return Results.NotFound();

    todos[index] = todos[index] with
    {
        Title = request.Title ?? todos[index].Title,
        IsComplete = request.IsComplete ?? todos[index].IsComplete
    };
    return Results.Ok(todos[index]);
});

app.MapDelete("/todos/{id}", (int id) =>
{
    int removed = todos.RemoveAll(t => t.Id == id);
    return removed > 0 ? Results.NoContent() : Results.NotFound();
});

public record CreateTodoRequest(string Title);
public record UpdateTodoRequest(string? Title, bool? IsComplete);
```

## Dependency injection in the API

Replace the in-memory list with a service:

```csharp
public interface ITodoService
{
    IReadOnlyList<Todo> GetAll();
    Todo? GetById(int id);
    Todo Create(string title);
    Todo? Update(int id, string? title, bool? isComplete);
    bool Delete(int id);
}

public class InMemoryTodoService : ITodoService
{
    private readonly List<Todo> _todos = [];
    private int _nextId = 1;

    public IReadOnlyList<Todo> GetAll() => _todos;
    public Todo? GetById(int id) => _todos.FirstOrDefault(t => t.Id == id);

    public Todo Create(string title)
    {
        var todo = new Todo(_nextId++, title, false);
        _todos.Add(todo);
        return todo;
    }

    public Todo? Update(int id, string? title, bool? isComplete)
    {
        int index = _todos.FindIndex(t => t.Id == id);
        if (index < 0) return null;

        _todos[index] = _todos[index] with
        {
            Title = title ?? _todos[index].Title,
            IsComplete = isComplete ?? _todos[index].IsComplete
        };
        return _todos[index];
    }

    public bool Delete(int id) => _todos.RemoveAll(t => t.Id == id) > 0;
}

// Registration
builder.Services.AddSingleton<ITodoService, InMemoryTodoService>();
```

Endpoints resolve `ITodoService` via parameter injection:

```csharp
app.MapGet("/todos", (ITodoService service) => service.GetAll());
```

## Middleware pipeline

Requests flow through middleware:

```
Request → HTTPS redirect → Routing → Endpoint → Response
```

Add middleware with `app.Use...`. Order matters. Common middleware: authentication, authorization, CORS, logging.

## Validation and errors

Return appropriate status codes:

| Code | Meaning |
|------|---------|
| 200 OK | Success with body |
| 201 Created | Resource created |
| 204 No Content | Success, no body |
| 400 Bad Request | Invalid input |
| 404 Not Found | Resource missing |
| 500 Internal Server Error | Unhandled exception |

Validate input early:

```csharp
app.MapPost("/todos", (CreateTodoRequest request, ITodoService service) =>
{
    if (string.IsNullOrWhiteSpace(request.Title))
        return Results.BadRequest("Title is required.");

    var todo = service.Create(request.Title.Trim());
    return Results.Created($"/todos/{todo.Id}", todo);
});
```

## What's next?

From here you can explore:

- **Entity Framework Core** — persist todos to SQL Server, PostgreSQL, SQLite
- **Authentication** — JWT, OAuth, ASP.NET Core Identity
- **Integration testing** — `WebApplicationFactory<T>`
- **Deployment** — Azure, Docker, IIS, Linux containers
- **Blazor / MAUI** — front ends on .NET

## Capstone exercise

Build a complete **Todo API** with:

1. `ITodoService` and in-memory implementation
2. CRUD endpoints with correct status codes
3. Swagger enabled in development
4. Input validation on create and update
5. Optional: JSON file persistence using Chapter 18 techniques

## Key takeaways

- **ASP.NET Core** builds cross-platform web APIs with minimal ceremony
- **Minimal APIs** map routes to delegates in `Program.cs`
- Use **records** for request/response models
- **Dependency injection** wires services into endpoints
- Return **`Results.*`** helpers for proper HTTP semantics
- **Swagger** documents and tests your API during development

> **Sample project:** [`samples/ch20-web-api`](../samples/ch20-web-api/) — run with `dotnet run --project ch20-web-api`, then open `/swagger`.

## Exercises

1. Add a `GET /todos/complete` endpoint returning only completed todos.
2. Register `ITodoService` and refactor all endpoints to use it.
3. Return `400` when creating a todo with an empty title.
4. Deploy the API locally and test all endpoints with Swagger or `curl`.

---

**Previous:** [Chapter 19: Dependency Injection](19-dependency-injection.md)
