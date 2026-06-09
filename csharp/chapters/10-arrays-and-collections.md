# Chapter 10: Arrays and Collections

Programs work with groups of data — scores, users, line items. C# provides **arrays** for fixed-size sequences and **generic collections** for dynamic, type-safe storage.

## Arrays

```csharp
int[] numbers = [10, 20, 30, 40, 50];
string[] names = new string[3];

numbers[0] = 99;
int length = numbers.Length;

foreach (int n in numbers)
    Console.WriteLine(n);
```

### Multidimensional arrays

```csharp
int[,] grid = new int[3, 3];   // 3x3 matrix
grid[1, 2] = 7;
```

### Jagged arrays

Array of arrays — each row can have different length:

```csharp
int[][] jagged =
[
    [1, 2],
    [3, 4, 5],
    [6]
];
```

## `List<T>`

Dynamic array — the most-used collection:

```csharp
var fruits = new List<string> { "apple", "banana" };
fruits.Add("cherry");
fruits.Remove("banana");
fruits.Contains("apple");          // true
fruits.Count;                      // 2
fruits.Sort();
```

## `Dictionary<TKey, TValue>`

Fast key-based lookup:

```csharp
var ages = new Dictionary<string, int>
{
    ["Alice"] = 30,
    ["Bob"] = 25
};

ages["Carol"] = 28;

if (ages.TryGetValue("Alice", out int age))
    Console.WriteLine(age);

foreach (var (name, value) in ages)
    Console.WriteLine($"{name}: {value}");
```

## `HashSet<T>`

Unique elements with fast `Contains`:

```csharp
var tags = new HashSet<string> { "csharp", "dotnet" };
tags.Add("csharp");    // ignored — duplicate
tags.Add("web");
// tags: csharp, dotnet, web
```

## `Queue<T>` and `Stack<T>`

```csharp
var queue = new Queue<string>();
queue.Enqueue("first");
queue.Enqueue("second");
string next = queue.Dequeue();   // "first"

var stack = new Stack<int>();
stack.Push(1);
stack.Push(2);
int top = stack.Pop();           // 2
```

## Choosing a collection

| Type | Use when |
|------|----------|
| `T[]` | Fixed size, performance-critical, interop |
| `List<T>` | Ordered sequence, index access, most default choice |
| `Dictionary<K,V>` | Lookup by unique key |
| `HashSet<T>` | Unique items, set operations |
| `Queue<T>` | FIFO processing |
| `Stack<T>` | LIFO processing |

## `IEnumerable<T>`

Most collections implement `IEnumerable<T>`, enabling `foreach` and LINQ (Chapter 12):

```csharp
IEnumerable<int> values = new List<int> { 1, 2, 3 };
```

Prefer declaring method parameters as `IEnumerable<T>` or `IReadOnlyList<T>` when you only need iteration — it accepts arrays, lists, and more.

## Collection expressions (C# 12+)

```csharp
int[] a = [1, 2, 3];
List<string> b = ["a", "b", "c"];
Span<int> c = [4, 5, 6];
```

## Key takeaways

- **Arrays** are fixed-size; **`List<T>`** grows dynamically
- **Dictionary** maps keys to values; use `TryGetValue` for safe lookup
- **HashSet** enforces uniqueness
- Choose the collection that matches your access pattern
- Program against `IEnumerable<T>` when possible for flexibility

> **Sample project:** [`samples/ch10-collections`](../samples/ch10-collections/)

## Exercises

1. Build a word frequency counter: split a sentence and count occurrences in a `Dictionary<string, int>`.
2. Remove duplicates from a `List<int>` using a `HashSet<int>`.
3. Implement a simple undo feature with `Stack<string>`.
4. Store student grades in a `Dictionary<string, List<int>>` and print each student's average.

---

**Previous:** [Chapter 9: Encapsulation and Properties](09-encapsulation-and-properties.md) · **Next:** [Chapter 11: Generics](11-generics.md)
