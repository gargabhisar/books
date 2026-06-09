# Chapter 16: Records, Tuples, and Pattern Matching

Modern C# reduces boilerplate for data-heavy code. **Records** bundle immutable data with value equality. **Tuples** group values without defining a type. **Pattern matching** replaces verbose type checks and switches with expressive syntax.

## Records

```csharp
public record Person(string Name, int Age);

var alice = new Person("Alice", 30);
var bob = new Person("Bob", 25);

Console.WriteLine(alice == bob);   // false — value equality
```

Records generate `Equals`, `GetHashCode`, `ToString`, and deconstruction automatically.

### with expressions

Non-destructive copy with changes:

```csharp
var older = alice with { Age = 31 };
```

### Positional vs traditional records

```csharp
// Positional — concise
public record Point(int X, int Y);

// Traditional — more control
public record Product
{
    public required string Name { get; init; }
    public decimal Price { get; init; }
}
```

Use records for DTOs, API models, and immutable value data.

## Tuples

```csharp
(string Name, int Score) GetTopStudent() => ("Alice", 95);

var result = GetTopStudent();
Console.WriteLine($"{result.Name}: {result.Score}");

// Deconstruction
var (name, score) = GetTopStudent();
```

Value tuples (`System.ValueTuple`) are structs — lightweight return types when defining a class feels heavy.

### Naming tuple elements

```csharp
var stats = (Count: 10, Total: 250.5m, Average: 25.05m);
Console.WriteLine(stats.Average);
```

## Pattern matching

### Type patterns

```csharp
static string Describe(object obj) => obj switch
{
    int n => $"Integer: {n}",
    string s => $"String: {s}",
    Person p => $"Person: {p.Name}",
    _ => "Unknown"
};
```

### Property patterns

```csharp
static string Classify(Person p) => p switch
{
    { Age: < 13 } => "child",
    { Age: < 20 } => "teen",
    { Age: >= 65 } => "senior",
    _ => "adult"
};
```

### Relational and logical patterns

```csharp
static string Grade(int score) => score switch
{
    >= 90 => "A",
    >= 80 => "B",
    >= 70 => "C",
    _ => "F"
};

// and, or, not
static bool IsWeekend(DayOfWeek day) => day is DayOfWeek.Saturday or DayOfWeek.Sunday;
```

### List patterns (C# 11+)

```csharp
static string Summarize(int[] numbers) => numbers switch
{
    [] => "empty",
    [var single] => $"one: {single}",
    [var first, var second] => $"pair: {first}, {second}",
    [var head, .. var tail] => $"head {head}, {tail.Length} more"
};
```

## switch expressions vs statements

Chapter 4 introduced `switch` expressions. Use them when returning a value:

```csharp
string direction = delta switch
{
    > 0 => "up",
    < 0 => "down",
    _ => "flat"
};
```

## Key takeaways

- **Records** provide immutable data with value equality and `with` copies
- **Tuples** group values without new types; deconstruct with `var (a, b) = ...`
- **Pattern matching** unifies type checks, property tests, and switches
- Use `switch` expressions for concise multi-branch logic
- Records + patterns excel at API and domain modeling

> **Sample project:** [`samples/ch16-records`](../samples/ch16-records/)

## Exercises

1. Define `record Address(string Street, string City, string Zip)` and use `with` to change city.
2. Return `(bool success, string message)` from a validation method and deconstruct the result.
3. Write a `switch` expression that classifies shapes by type and prints area.
4. Use list patterns to match the first element of an `int[]` if it is even.

---

**Previous:** [Chapter 15: Async and Await](15-async-and-await.md) · **Next:** [Chapter 17: Nullable Reference Types](17-nullable-reference-types.md)
