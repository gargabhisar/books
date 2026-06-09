// Chapter 20: Building a Web API
// Run: dotnet run --project ch20-web-api
// Then open https://localhost:<port>/swagger

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<ITodoService, InMemoryTodoService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/hello", () => "Hello from Todo API!");

app.MapGet("/todos", (ITodoService service) => service.GetAll());

app.MapGet("/todos/complete", (ITodoService service) => service.GetComplete());

app.MapGet("/todos/{id}", (int id, ITodoService service) =>
    service.GetById(id) is Todo todo ? Results.Ok(todo) : Results.NotFound());

app.MapPost("/todos", (CreateTodoRequest request, ITodoService service) =>
{
    if (string.IsNullOrWhiteSpace(request.Title))
        return Results.BadRequest("Title is required.");

    var todo = service.Create(request.Title.Trim());
    return Results.Created($"/todos/{todo.Id}", todo);
});

app.MapPut("/todos/{id}", (int id, UpdateTodoRequest request, ITodoService service) =>
    service.Update(id, request.Title, request.IsComplete) is Todo todo
        ? Results.Ok(todo)
        : Results.NotFound());

app.MapDelete("/todos/{id}", (int id, ITodoService service) =>
    service.Delete(id) ? Results.NoContent() : Results.NotFound());

app.Run();
