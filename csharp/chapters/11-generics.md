# Chapter 11: Generics

Before generics, collections stored `object` and required casting. **Generics** let you write type-safe, reusable code that works with any type while keeping compile-time checking.

## Generic classes

```csharp
public class Box<T>
{
    public T Value { get; set; }

    public Box(T value) => Value = value;
}

var intBox = new Box<int>(42);
var nameBox = new Box<string>("Alice");
```

The compiler generates specialized code for each value of `T`. No boxing for value types, no casts on retrieval.

## Generic methods

```csharp
static void Swap<T>(ref T a, ref T b)
{
    (a, b) = (b, a);
}

int x = 1, y = 2;
Swap(ref x, ref y);   // x=2, y=1

string s = "hi", t = "bye";
Swap(ref s, ref t);
```

Type inference often supplies `T` from arguments:

```csharp
Swap(ref x, ref y);   // T inferred as int
```

## Type constraints

Restrict what `T` can be:

```csharp
public class Repository<T> where T : class, IEntity, new()
{
    private readonly List<T> _items = [];

    public T Create()
    {
        var item = new T();
        _items.Add(item);
        return item;
    }
}
```

| Constraint | Meaning |
|------------|---------|
| `where T : class` | Reference type only |
| `where T : struct` | Value type only |
| `where T : notnull` | Non-nullable |
| `where T : new()` | Has parameterless constructor |
| `where T : BaseClass` | Inherits from base |
| `where T : IInterface` | Implements interface |

## Multiple type parameters

```csharp
public class Pair<TFirst, TSecond>
{
    public TFirst First { get; }
    public TSecond Second { get; }

    public Pair(TFirst first, TSecond second) =>
        (First, Second) = (first, second);
}

var pair = new Pair<string, int>("age", 30);
```

## Generics in the framework

You already use generics constantly:

- `List<T>`, `Dictionary<TKey, TValue>`, `HashSet<T>`
- `Task<T>`, `Nullable<T>`, `IEnumerable<T>`
- `Action<T>`, `Func<T, TResult>` (Chapter 14)

## Covariance and contravariance

Advanced topic for interface and delegate type parameters:

- `IEnumerable<out T>` — covariant (`out`): can treat `IEnumerable<Dog>` as `IEnumerable<Animal>`
- `Action<in T>` — contravariant (`in`): reverse direction

You won't declare these often, but you'll see them in framework types.

## Key takeaways

- **Generics** eliminate casts and boxing in collections and utilities
- Apply constraints with `where T : ...` to use specific operations on `T`
- The compiler infers type arguments when possible
- Framework collections and delegates are built on generics

> **Sample project:** [`samples/ch11-generics`](../samples/ch11-generics/)

## Exercises

1. Implement a generic `Stack<T>` with `Push`, `Pop`, and `Peek`.
2. Write `static T Max<T>(T a, T b) where T : IComparable<T>`.
3. Create `Cache<TKey, TValue>` wrapping a `Dictionary` with `Get` and `Set`.
4. Explain why `List<object>` is worse than `List<string>` for storing strings.

---

**Previous:** [Chapter 10: Arrays and Collections](10-arrays-and-collections.md) · **Next:** [Chapter 12: LINQ](12-linq.md)
