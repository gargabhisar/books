public class ShoppingCart
{
    private readonly List<string> _items = [];

    public int ItemCount => _items.Count;

    public void Add(string item) => _items.Add(item);

    public void Remove(string item) => _items.Remove(item);

    public void Print()
    {
        Console.WriteLine($"Cart ({ItemCount} items):");
        foreach (string item in _items)
            Console.WriteLine($"  - {item}");
    }
}
