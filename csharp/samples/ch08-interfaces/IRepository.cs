public interface IEntity
{
    int Id { get; }
}

public interface IRepository<T> where T : IEntity
{
    T? GetById(int id);
    void Add(T entity);
    bool Delete(int id);
    IReadOnlyList<T> GetAll();
}

public record Product(int Id, string Name, decimal Price) : IEntity;

public class InMemoryRepository<T> : IRepository<T> where T : IEntity
{
    private readonly List<T> _items = [];

    public T? GetById(int id) => _items.FirstOrDefault(x => x.Id == id);

    public void Add(T entity) => _items.Add(entity);

    public bool Delete(int id)
    {
        int removed = _items.RemoveAll(x => x.Id == id);
        return removed > 0;
    }

    public IReadOnlyList<T> GetAll() => _items;
}
