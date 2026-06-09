# Chapter 14: Delegates, Events, and Lambdas

A **delegate** is a type-safe reference to a method. **Lambdas** are concise inline methods. **Events** let objects notify subscribers when something happens. Together they power callbacks, LINQ, and UI frameworks.

## Delegates

```csharp
public delegate int MathOperation(int a, int b);

MathOperation add = (a, b) => a + b;
MathOperation multiply = (a, b) => a * b;

Console.WriteLine(add(3, 4));        // 7
Console.WriteLine(multiply(3, 4));   // 12
```

Delegates are multicast — combine with `+` and `-`:

```csharp
MathOperation combined = add + multiply;   // invokes both (rare pattern)
```

## Built-in delegate types

Prefer these over custom delegates:

| Type | Signature |
|------|-----------|
| `Action` | `void()` |
| `Action<T>` | `void(T)` |
| `Action<T1,T2>` | `void(T1, T2)` |
| `Func<TResult>` | `TResult()` |
| `Func<T, TResult>` | `TResult(T)` |
| `Predicate<T>` | `bool(T)` |

```csharp
Func<int, int, int> add = (a, b) => a + b;
Action<string> log = msg => Console.WriteLine(msg);
Predicate<int> isEven = n => n % 2 == 0;
```

## Lambda expressions

```csharp
// Expression lambda
Func<int, int> square = x => x * x;

// Statement lambda
Action<int> print = x =>
{
    var squared = x * x;
    Console.WriteLine(squared);
};

// Multiple parameters
Func<int, int, int> add = (a, b) => a + b;

// No parameters
Action greet = () => Console.WriteLine("Hello");
```

## Closures

Lambdas can capture variables from the enclosing scope:

```csharp
int factor = 10;
Func<int, int> scale = x => x * factor;
factor = 20;
Console.WriteLine(scale(5));   // 100, not 50
```

Captured variables are shared, not copied at creation time. Be careful in loops and async code.

## Events

**Events** restrict delegates so only the declaring class can raise them:

```csharp
public class Button
{
    public event Action? Clicked;

    public void Click() => Clicked?.Invoke();
}

var button = new Button();
button.Clicked += () => Console.WriteLine("Button clicked!");
button.Click();   // Button clicked!
```

`?.Invoke()` safely handles no subscribers.

### EventHandler pattern

```csharp
public class DownloadManager
{
    public event EventHandler<string>? DownloadCompleted;

    protected virtual void OnDownloadCompleted(string file) =>
        DownloadCompleted?.Invoke(this, file);
}
```

Subscribe with `+=`, unsubscribe with `-=` to avoid memory leaks.

## Lambdas in LINQ

LINQ is built on delegates:

```csharp
var adults = people.Where(p => p.Age >= 18);
var names = adults.Select(p => p.Name);
```

The compiler converts lambdas to delegate instances or expression trees (`IQueryable`).

## Key takeaways

- **Delegates** reference methods; use `Func` and `Action` in modern code
- **Lambdas** (`=>`) create inline delegates succinctly
- **Closures** capture outer variables by reference
- **Events** encapsulate publish/subscribe with `+=` / `-=`
- LINQ, async callbacks, and UI handlers all rely on delegates

> **Sample project:** [`samples/ch14-delegates`](../samples/ch14-delegates/)

## Exercises

1. Store math operations in a `Dictionary<string, Func<int,int,int>>` and invoke by name.
2. Build `Timer` that raises `Tick` every second (use `Task.Delay` in a loop).
3. Use a lambda to sort a list of strings by length descending.
4. Explain why unsubscribing events matters for long-lived publishers.

---

**Previous:** [Chapter 13: Exception Handling](13-exception-handling.md) · **Next:** [Chapter 15: Async and Await](15-async-and-await.md)
