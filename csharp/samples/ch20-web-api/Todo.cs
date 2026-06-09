public record Todo(int Id, string Title, bool IsComplete);

public record CreateTodoRequest(string Title);

public record UpdateTodoRequest(string? Title, bool? IsComplete);
