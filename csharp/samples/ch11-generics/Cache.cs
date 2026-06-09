public class Cache<TKey, TValue> where TKey : notnull
{
    private readonly Dictionary<TKey, TValue> _store = new();

    public void Set(TKey key, TValue value) => _store[key] = value;

    public bool TryGet(TKey key, out TValue? value) => _store.TryGetValue(key, out value);

    public int Count => _store.Count;
}
