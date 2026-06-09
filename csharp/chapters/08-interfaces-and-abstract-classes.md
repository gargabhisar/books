# Chapter 8: Interfaces and Abstract Classes

Inheritance gives you one base class. Real designs often need multiple contracts — "can be saved," "can be compared," "can be drawn." **Interfaces** define those contracts. **Abstract classes** sit between a full base class and a pure contract: shared implementation with required overrides.

## Interfaces

An **interface** is a type that defines members without implementation (until C# 8 default methods):

```csharp
public interface IShape
{
    double Area();
    string Describe();
}
```

A class **implements** an interface with `: IShape`:

```csharp
public class Circle : IShape
{
    public double Radius { get; }
    public Circle(double radius) => Radius = radius;

    public double Area() => Math.PI * Radius * Radius;
    public string Describe() => $"Circle r={Radius}";
}
```

Unlike classes, a type can implement **multiple interfaces**:

```csharp
public class Document : IComparable<Document>, IDisposable
{
    public string Title { get; set; }
    public int CompareTo(Document? other) =>
        string.Compare(Title, other?.Title, StringComparison.Ordinal);

    public void Dispose() => Console.WriteLine("Document disposed");
}
```

### Interface naming

By convention, interfaces start with `I`: `IDisposable`, `IEnumerable<T>`, `IRepository`.

### Interface vs class inheritance

| Feature | Interface | Class inheritance |
|---------|-----------|-------------------|
| Multiple inheritance | Yes (many interfaces) | No (one base class) |
| Implementation | None by default | Full inherited implementation |
| Fields | Not allowed (except static in modern C#) | Allowed |
| Constructors | No | Yes |

## Abstract classes

An **abstract class** cannot be instantiated. It may contain both implemented and abstract members:

```csharp
public abstract class Shape
{
    public abstract double Area();

    public virtual string Describe() =>
        $"{GetType().Name} with area {Area():F2}";
}

public class Rectangle : Shape
{
    public double Width { get; }
    public double Height { get; }

    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }

    public override double Area() => Width * Height;
}
```

You cannot write `new Shape()`. Subclasses **must** implement `Area()`.

### Abstract class vs interface

| Use abstract class when | Use interface when |
|-------------------------|-------------------|
| Subtypes share significant code | Types need a contract only |
| You want protected members | Multiple unrelated types need the same capability |
| You need fields or constructors | You want maximum flexibility |

Many designs use both: `abstract class Animal` with `interface IMovable`.

## Default interface methods (C# 8+)

Interfaces can provide default implementations:

```csharp
public interface ILogger
{
    void Log(string message);

    void LogError(string message) =>
        Log($"ERROR: {message}");
}
```

Implementers get `LogError` for free unless they override it. Use sparingly — overuse blurs the line between interfaces and base classes.

## Common framework interfaces

### `IDisposable`

Releases unmanaged resources:

```csharp
public class FileReader : IDisposable
{
    private readonly StreamReader _reader;

    public FileReader(string path) =>
        _reader = new StreamReader(path);

    public void Dispose() => _reader.Dispose();
}

using var reader = new FileReader("data.txt");
// Dispose called automatically at end of scope
```

### `IEnumerable<T>`

Enables `foreach` iteration. Implement `GetEnumerator()` or use `yield return` (Chapter 12).

### `IComparable<T>`

Defines natural sort order via `CompareTo`.

## Explicit interface implementation

When a class implements two interfaces with the same method signature, or you want to hide the interface member:

```csharp
public class Widget : IEquatable<Widget>
{
    public int Id { get; }

    bool IEquatable<Widget>.Equals(Widget? other) =>
        other is not null && Id == other.Id;
}
```

Call it only through the interface: `((IEquatable<Widget>)widget).Equals(other)`.

## Putting it together: payment processors

```csharp
public interface IPaymentProcessor
{
    bool ProcessPayment(decimal amount);
}

public class CreditCardProcessor : IPaymentProcessor
{
    public bool ProcessPayment(decimal amount) =>
        amount > 0 && amount <= 10_000;
}

public class PayPalProcessor : IPaymentProcessor
{
    public bool ProcessPayment(decimal amount) =>
        amount > 0;
}

static void Checkout(IPaymentProcessor processor, decimal total)
{
    if (processor.ProcessPayment(total))
        Console.WriteLine($"Paid {total:C}");
    else
        Console.WriteLine("Payment failed.");
}
```

`Checkout` depends on the **contract** (`IPaymentProcessor`), not a concrete class — the heart of dependency inversion (Chapter 19).

## Key takeaways

- **Interfaces** define contracts; classes can implement many
- **Abstract classes** provide partial implementation and force overrides
- Choose interfaces for flexibility; abstract classes for shared code
- Framework interfaces (`IDisposable`, `IEnumerable<T>`, `IComparable<T>`) appear everywhere
- Program to interfaces, not concrete types

> **Sample project:** [`samples/ch08-interfaces`](../samples/ch08-interfaces/)

## Exercises

1. Define `IAnimal` with `Speak()` and implement it on `Dog` and `Cat`.
2. Convert Chapter 7's `Shape` to an abstract class with abstract `Area()`.
3. Create `IRepository<T>` with `GetById`, `Add`, `Delete` and implement `InMemoryRepository<T>`.
4. Implement `IDisposable` on a class that holds a `List<string>` and clears it on dispose.

---

**Previous:** [Chapter 7: Inheritance and Polymorphism](07-inheritance-and-polymorphism.md) · **Next:** [Chapter 9: Encapsulation and Properties](09-encapsulation-and-properties.md)
