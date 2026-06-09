// Chapter 11: Generics
// Run: dotnet run --project ch11-generics

var intStack = new Stack<int>();
intStack.Push(10);
intStack.Push(20);
intStack.Push(30);
Console.WriteLine($"Peek: {intStack.Peek()}, Pop: {intStack.Pop()}, Count: {intStack.Count}");

var nameStack = new Stack<string>();
nameStack.Push("Alice");
nameStack.Push("Bob");
Console.WriteLine($"Pop: {nameStack.Pop()}");

Console.WriteLine();

Console.WriteLine($"Max(3, 7) = {Max(3, 7)}");
Console.WriteLine($"Max('a', 'z') = {Max('a', 'z')}");

Console.WriteLine();

var cache = new Cache<string, int>();
cache.Set("hits", 42);
cache.Set("misses", 3);
if (cache.TryGet("hits", out int hits))
    Console.WriteLine($"Cache: hits={hits}, entries={cache.Count}");

static T Max<T>(T a, T b) where T : IComparable<T> =>
    a.CompareTo(b) >= 0 ? a : b;
