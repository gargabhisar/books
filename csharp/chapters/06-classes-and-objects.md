# Chapter 6: Classes and Objects

So far, most of your code has lived in static methods and top-level statements. Real applications model **things** — users, orders, bank accounts — as **objects**. This chapter introduces the class: the blueprint for those objects.

## What is a class?

A **class** is a type that defines data (fields and properties) and behavior (methods). An **object** is an instance of a class — a concrete example created at runtime.

```csharp
public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }

    public void Introduce() =>
        Console.WriteLine($"I'm {Name}, {Age} years old.");
}

var person = new Person { Name = "Alice", Age = 30 };
person.Introduce();   // I'm Alice, 30 years old.
```

Think of a class as a cookie cutter and an object as the cookie. One class, many instances — each with its own data.

## Fields, properties, and methods

A class has three kinds of members:

| Member | Purpose | Example |
|--------|---------|---------|
| **Field** | Raw data storage | `private decimal _balance;` |
| **Property** | Controlled access to data | `public string Name { get; set; }` |
| **Method** | Behavior / actions | `public void Deposit(decimal amount)` |

### Fields

Fields hold data directly. By convention, private fields use an underscore prefix:

```csharp
public class Counter
{
    private int _count;

    public void Increment() => _count++;
    public int GetCount() => _count;
}
```

Prefer **properties** over public fields. Properties let you validate or compute values without changing the public API.

### Properties

Auto-properties are the most common form:

```csharp
public class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int Pages { get; set; }
}
```

The compiler creates a hidden backing field. `{ get; set; }` means both read and write are allowed.

### Methods

Instance methods operate on the object's data:

```csharp
public class Rectangle
{
    public double Width { get; set; }
    public double Height { get; set; }

    public double Area() => Width * Height;
    public double Perimeter() => 2 * (Width + Height);
}
```

## Creating objects

Use the `new` keyword to allocate an object on the heap and call a constructor:

```csharp
var book = new Book();
book.Title = "The C# Player's Guide";
book.Author = "RB Whitaker";
book.Pages = 400;

var rect = new Rectangle { Width = 10, Height = 5 };
Console.WriteLine(rect.Area());   // 50
```

## Constructors

A **constructor** runs when an object is created. It has the same name as the class and no return type:

```csharp
public class Person
{
    public string Name { get; }
    public int Age { get; }

    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }
}

var bob = new Person("Bob", 25);
```

### Constructor overloading

Define multiple constructors with different parameters:

```csharp
public class Person
{
    public string Name { get; }
    public int Age { get; }

    public Person(string name) : this(name, 0) { }

    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }
}
```

### Constructor chaining with `: this(...)`

The `: this(name, 0)` syntax calls another constructor in the same class before the body runs. This avoids duplicating initialization logic.

You can also chain to a base class constructor with `: base(...)` (Chapter 7).

### Primary constructors (C# 12+)

Modern C# lets you declare constructor parameters directly on the class:

```csharp
public class Person(string name, int age)
{
    public string Name { get; } = name;
    public int Age { get; } = age;
}
```

This is syntactic sugar — it compiles to a traditional constructor. Use it when it keeps the class concise.

## Object initializers

Set properties inline when creating an object:

```csharp
var book = new Book
{
    Title = "Clean Code",
    Author = "Robert C. Martin",
    Pages = 464
};
```

Object initializers work with any constructor:

```csharp
var person = new Person("Alice", 30) { /* extra props if any */ };
```

## The `this` keyword

`this` refers to the current instance:

```csharp
public class Point
{
    public int X { get; set; }
    public int Y { get; set; }

    public void Move(int x, int y)
    {
        this.X = x;   // disambiguate from parameters
        this.Y = y;
    }

    public double DistanceTo(Point other) =>
        Math.Sqrt(Math.Pow(this.X - other.X, 2) + Math.Pow(this.Y - other.Y, 2));
}
```

Use `this` when parameter names shadow field or property names, or when passing the current object to another method.

## Access modifiers

Control who can see each member:

| Modifier | Accessible from |
|----------|-----------------|
| `public` | Anywhere |
| `private` | Only within the same class |
| `protected` | Same class and derived classes (Chapter 7) |
| `internal` | Same assembly (project) |

Default for class members is `private`. Default for top-level classes is `internal`.

**Encapsulation** means keeping fields private and exposing behavior through public methods and properties. Chapter 9 goes deeper; the pattern starts here:

```csharp
public class BankAccount
{
    private decimal _balance;

    public string AccountHolder { get; }
    public decimal Balance => _balance;

    public BankAccount(string accountHolder, decimal initialDeposit = 0)
    {
        AccountHolder = accountHolder;
        if (initialDeposit < 0)
            throw new ArgumentException("Initial deposit cannot be negative.");
        _balance = initialDeposit;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Deposit must be positive.");
        _balance += amount;
    }

    public bool Withdraw(decimal amount)
    {
        if (amount <= 0 || amount > _balance)
            return false;
        _balance -= amount;
        return true;
    }
}
```

Runnable version: [`samples/ch06-classes`](../samples/ch06-classes/).

## Static members

**Instance members** belong to each object. **Static members** belong to the class itself — shared across all instances:

```csharp
public class Employee
{
    public static int Count { get; private set; }

    public string Name { get; }
    public int Id { get; }

    public Employee(string name)
    {
        Name = name;
        Id = ++Count;
    }
}

var alice = new Employee("Alice");   // Id = 1
var bob = new Employee("Bob");       // Id = 2
Console.WriteLine(Employee.Count);   // 2
```

Call static members on the type, not an instance:

```csharp
Employee.Count;    // correct
alice.Count;       // compile error
```

Use static for:
- Utility methods that don't need instance state (`Math.Max`)
- Shared counters or configuration
- Factory methods

## Static classes

A **static class** can only contain static members and cannot be instantiated:

```csharp
public static class StringHelper
{
    public static bool IsNullOrEmpty(string? value) =>
        string.IsNullOrEmpty(value);

    public static string Reverse(string input) =>
        new string(input.Reverse().ToArray());
}
```

`Math` and `Console` are static classes. You cannot use `new` on them.

## Classes vs structs

C# has two categories of custom types:

| | **Class** | **Struct** |
|---|-----------|------------|
| Type kind | Reference type | Value type |
| Stored on | Heap (usually) | Stack (usually) |
| Assignment | Copies reference | Copies entire value |
| Default | `null` | All fields zeroed |
| Inheritance | Yes | No (implicitly sealed) |
| Use when | Identity matters, larger objects | Small, immutable data |

### Reference semantics (classes)

```csharp
var a = new Point { X = 1, Y = 2 };   // class
var b = a;
b.X = 99;
// a.X is also 99 — both refer to the same object
```

### Value semantics (structs)

```csharp
var a = new Point { X = 1, Y = 2 };   // struct
var b = a;
b.X = 99;
// a.X is still 1 — b is an independent copy
```

Define a struct with the `struct` keyword:

```csharp
public struct Point
{
    public int X { get; set; }
    public int Y { get; set; }

    public double DistanceToOrigin() =>
        Math.Sqrt(X * X + Y * Y);
}
```

### When to use structs

Use structs for small, immutable value-like data:

- Coordinates, dates, money amounts
- Types where equality means "same values," not "same object"
- Types under ~16 bytes with few fields

Use classes for everything else — especially when you need inheritance or shared mutable state.

### `readonly struct`

Mark a struct as `readonly` to make all fields immutable after construction:

```csharp
public readonly struct Money
{
    public decimal Amount { get; }
    public string Currency { get; }

    public Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }
}
```

### `ref struct` (brief)

`ref struct` types must live on the stack and cannot be boxed. They appear in high-performance APIs like `Span<T>`. You won't need them often as a beginner.

## Garbage collection

C# uses automatic **garbage collection (GC)**. When no references point to an object, the runtime eventually reclaims its memory. You don't call `free` or `delete`.

```csharp
var account = new BankAccount("Alice", 100);
account = null;   // old object is eligible for GC (eventually)
```

Implications:
- Don't rely on object destructors for critical cleanup — use `IDisposable` (Chapter 13)
- Holding references longer than needed increases memory use
- Value types (structs, primitives) are not garbage-collected — they're stack-allocated or inline in objects

## Putting it together: ShoppingCart

```csharp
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
```

The cart **encapsulates** its list — callers use `Add` and `Remove` instead of manipulating a public list directly.

## Common pitfalls

**Public mutable fields.** Use properties with validation instead of `public decimal Balance;`.

**Confusing static and instance.** Static methods cannot access instance members without an instance.

**Structs with mutable state.** Mutable structs cause subtle bugs when copied. Prefer immutable `readonly struct` or use a class.

**Shallow copies.** Assigning one reference-type variable to another shares the object. Clone or copy explicitly when you need independence.

## Key takeaways

- A **class** is a blueprint; an **object** is an instance created with `new`
- **Fields** store data; **properties** expose it; **methods** define behavior
- **Constructors** initialize new objects; chain them with `: this(...)` or `: base(...)`
- **Encapsulation** hides internal state behind a public API
- **Static** members belong to the type; **instance** members belong to each object
- **Structs** are value types (copied on assignment); **classes** are reference types
- The GC reclaims heap memory when objects are no longer referenced

## Exercises

1. Create a `Book` class with `Title`, `Author`, `Pages`, and a `Describe()` method that prints a one-line summary.
2. Add a constructor to `Book` that requires `Title` and `Author`, with `Pages` defaulting to 0.
3. Implement `BankAccount` with `Deposit`, `Withdraw`, and a read-only `Balance` property. Prevent negative deposits and overdrafts.
4. Create a `readonly struct` `Temperature` with `Celsius` and a method `ToFahrenheit()`.
5. Run [`samples/ch06-classes`](../samples/ch06-classes/) and extend `ShoppingCart` with a `Clear()` method.

---

**Previous:** [Chapter 5: Methods and Parameters](05-methods-and-parameters.md) · **Next:** [Chapter 7: Inheritance and Polymorphism](07-inheritance-and-polymorphism.md)
