public class Stack<T>
{
    private readonly List<T> _items = [];

    public void Push(T item) => _items.Add(item);

    public T Pop()
    {
        if (_items.Count == 0)
            throw new InvalidOperationException("Stack is empty.");
        T item = _items[^1];
        _items.RemoveAt(_items.Count - 1);
        return item;
    }

    public T Peek() => _items.Count == 0
        ? throw new InvalidOperationException("Stack is empty.")
        : _items[^1];

    public int Count => _items.Count;
}
