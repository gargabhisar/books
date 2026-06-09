# Chapter 12: LINQ

**LINQ** (Language Integrated Query) queries collections, databases, and XML with a consistent API. Whether you filter a list or query SQL, the patterns feel familiar.

## Why LINQ?

Without LINQ:

```csharp
var result = new List<string>();
foreach (var p in people)
{
    if (p.Age >= 18)
        result.Add(p.Name);
}
result.Sort();
```

With LINQ:

```csharp
var result = people
    .Where(p => p.Age >= 18)
    .Select(p => p.Name)
    .OrderBy(n => n)
    .ToList();
```

Declarative, composable, readable.

## Method syntax

```csharp
var numbers = new[] { 3, 1, 4, 1, 5, 9 };

var evens = numbers.Where(n => n % 2 == 0);
var doubled = numbers.Select(n => n * 2);
var sorted = numbers.OrderBy(n => n);
var sum = numbers.Sum();
var max = numbers.Max();
```

### Common operators

| Operator | Purpose |
|----------|---------|
| `Where` | Filter |
| `Select` | Project / transform |
| `OrderBy` / `OrderByDescending` | Sort |
| `GroupBy` | Group by key |
| `First` / `FirstOrDefault` | First element |
| `Single` / `SingleOrDefault` | Exactly one element |
| `Any` / `All` | Existential checks |
| `Count` / `Sum` / `Average` | Aggregations |
| `Distinct` | Remove duplicates |
| `Take` / `Skip` | Pagination |
| `ToList` / `ToArray` | Materialize |

## Query syntax

```csharp
var adults = from p in people
             where p.Age >= 18
             orderby p.Name
             select p.Name;
```

Compiles to the same method calls. Most teams prefer method syntax for simple chains.

## Deferred execution

LINQ to Objects is **lazy** — the query runs when you enumerate:

```csharp
var query = numbers.Where(n => n > 2);   // nothing executed yet
foreach (var n in query) { }              // now it runs
var list = query.ToList();                  // executes and caches
```

Modifying the source after defining the query affects results on next enumeration (for in-memory collections).

## Chaining example

```csharp
public record Order(string Customer, decimal Total, DateTime Date);

var orders = new List<Order>
{
    new("Alice", 100, new DateTime(2024, 1, 15)),
    new("Bob", 250, new DateTime(2024, 2, 1)),
    new("Alice", 75, new DateTime(2024, 3, 10)),
};

var topCustomers = orders
    .GroupBy(o => o.Customer)
    .Select(g => new { Customer = g.Key, Total = g.Sum(o => o.Total) })
    .OrderByDescending(x => x.Total)
    .Take(3);

foreach (var c in topCustomers)
    Console.WriteLine($"{c.Customer}: {c.Total:C}");
```

## IEnumerable vs IQueryable

| | `IEnumerable<T>` | `IQueryable<T>` |
|---|------------------|-----------------|
| Executes | In memory (LINQ to Objects) | Provider translates (e.g. SQL) |
| Used with | Lists, arrays | EF Core, databases |

Same LINQ methods, different execution engine.

## yield return

Create sequences without building a full list:

```csharp
static IEnumerable<int> GetPrimes(int max)
{
    for (int n = 2; n <= max; n++)
    {
        if (IsPrime(n))
            yield return n;
    }
}

foreach (int p in GetPrimes(20))
    Console.WriteLine(p);
```

## Key takeaways

- LINQ uses **method syntax** or **query syntax** — method syntax is more common
- Operators chain together; execution is **deferred** until enumeration
- `Where`, `Select`, `OrderBy`, `GroupBy` cover most everyday queries
- `IQueryable<T>` pushes queries to databases via EF Core
- `yield return` builds custom sequences lazily

> **Sample project:** [`samples/ch12-linq`](../samples/ch12-linq/)

## Exercises

1. Given a list of products, find names of items priced over $50, sorted by price.
2. Group orders by month and compute total revenue per month.
3. Write `GetPrimes` with `yield return` and print primes under 50.
4. Use `Any` and `All` to validate a list of passwords (length ≥ 8, contains a digit).

---

**Previous:** [Chapter 11: Generics](11-generics.md) · **Next:** [Chapter 13: Exception Handling](13-exception-handling.md)
