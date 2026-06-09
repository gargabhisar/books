# Chapter 9: Encapsulation and Properties

**Encapsulation** bundles data and behavior inside a class and controls what outsiders can see and change. Chapter 6 introduced the idea; this chapter goes deep on **properties** — the primary mechanism for controlled access in C#.

## Why encapsulate?

```csharp
// Bad: anyone can set a negative balance
public class BankAccount
{
    public decimal Balance;
}

// Good: validation inside the class
public class BankAccount
{
    private decimal _balance;
    public decimal Balance => _balance;

    public void Deposit(decimal amount)
    {
        if (amount <= 0) throw new ArgumentException("Amount must be positive.");
        _balance += amount;
    }
}
```

The class enforces its own rules. Callers cannot bypass validation.

## Auto-properties

The compiler generates a hidden backing field:

```csharp
public class Product
{
    public string Name { get; set; }
    public decimal Price { get; set; }
}
```

## Full properties with backing fields

When you need validation or computed logic:

```csharp
public class Temperature
{
    private double _celsius;

    public double Celsius
    {
        get => _celsius;
        set
        {
            if (value < -273.15)
                throw new ArgumentOutOfRangeException(nameof(value), "Below absolute zero.");
            _celsius = value;
        }
    }

    public double Fahrenheit
    {
        get => _celsius * 9 / 5 + 32;
        set => Celsius = (value - 32) * 5 / 9;
    }
}
```

## Access modifiers on accessors

Restrict who can read or write:

```csharp
public class Order
{
    public int Id { get; private set; }
    public string Status { get; private set; } = "Pending";
    public decimal Total { get; init; }

    public void Ship() => Status = "Shipped";
}
```

| Pattern | Meaning |
|---------|---------|
| `{ get; set; }` | Public read and write |
| `{ get; private set; }` | Public read, class-only write |
| `{ get; init; }` | Set only during construction / object initializer |
| `{ get; }` | Read-only after construction |

## Init-only properties (C# 9+)

`init` allows setting during object creation but not afterward:

```csharp
public class User
{
    public required string Email { get; init; }
    public string Name { get; init; } = "";
}

var user = new User { Email = "a@b.com", Name = "Alice" };
// user.Email = "other";   // Compile error
```

## Required properties (C# 11+)

`required` forces callers to set the property in an object initializer or constructor:

```csharp
public class Book
{
    public required string Title { get; init; }
    public required string Author { get; init; }
}

var book = new Book { Title = "1984", Author = "Orwell" };
```

## Expression-bodied properties

```csharp
public class Circle
{
    public double Radius { get; set; }
    public double Area => Math.PI * Radius * Radius;
    public double Diameter => Radius * 2;
}
```

## Indexers

Properties that take parameters:

```csharp
public class WeekDays
{
    private readonly string[] _days =
        ["Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun"];

    public string this[int index] => _days[index];
}

var days = new WeekDays();
Console.WriteLine(days[0]);   // Mon
```

## Records preview

**Records** (Chapter 16) provide concise immutable data types with value equality:

```csharp
public record Point(int X, int Y);
```

Use records for DTOs and value-like data; use classes when identity and mutable state matter.

## Key takeaways

- Hide fields (`private`); expose **properties** with controlled access
- Use **auto-properties** for simple cases; full properties for validation
- `init` and `required` support immutable, safe object construction
- Expression-bodied properties work for computed values
- **Indexers** let instances be indexed like arrays

> **Sample project:** [`samples/ch09-encapsulation`](../samples/ch09-encapsulation/)

## Exercises

1. Create `EmailAddress` with a private setter that validates the format contains `@`.
2. Build `Counter` with a read-only `Value` property incremented only via `Increment()`.
3. Use `required` and `init` on a `Product` record-like class.
4. Add an indexer to a `Matrix` class that returns elements by row and column.

---

**Previous:** [Chapter 8: Interfaces and Abstract Classes](08-interfaces-and-abstract-classes.md) · **Next:** [Chapter 10: Arrays and Collections](10-arrays-and-collections.md)
