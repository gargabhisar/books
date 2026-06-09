public interface ITodoService
{
    IReadOnlyList<Todo> GetAll();
    IReadOnlyList<Todo> GetComplete();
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
    public IReadOnlyList<Todo> GetComplete() => _todos.Where(t => t.IsComplete).ToList();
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
