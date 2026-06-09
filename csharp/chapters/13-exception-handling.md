# Chapter 13: Exception Handling

Runtime errors happen — bad input, missing files, network failures. **Exceptions** signal problems. **try/catch/finally** lets you recover, log, or fail gracefully instead of crashing silently.

## try / catch / finally

```csharp
try
{
    int value = int.Parse(userInput);
    Console.WriteLine($"You entered {value}");
}
catch (FormatException ex)
{
    Console.WriteLine($"Invalid number: {ex.Message}");
}
catch (OverflowException)
{
    Console.WriteLine("Number too large.");
}
finally
{
    Console.WriteLine("Done processing input.");
}
```

`finally` runs whether an exception occurred or not — ideal for cleanup.

## The exception hierarchy

All exceptions inherit from `Exception`:

```
Exception
├── SystemException
│   ├── NullReferenceException
│   ├── ArgumentException
│   │   ├── ArgumentNullException
│   │   └── ArgumentOutOfRangeException
│   ├── InvalidOperationException
│   └── ...
└── ApplicationException (custom apps)
```

Catch **most specific** exceptions first, **general** ones last:

```csharp
catch (ArgumentNullException) { }
catch (ArgumentException) { }
catch (Exception) { }   // last resort
```

## Throwing exceptions

```csharp
static decimal Divide(decimal a, decimal b)
{
    if (b == 0)
        throw new DivideByZeroException("Cannot divide by zero.");
    return a / b;
}
```

Use exceptions for **exceptional** conditions, not normal control flow. Prefer `TryParse` over `catch` for expected failures.

### Rethrowing

```csharp
catch (IOException ex)
{
    _logger.LogError(ex, "File read failed");
    throw;   // preserves stack trace
}
```

Use `throw;` not `throw ex;` — the latter resets the stack trace.

## Custom exceptions

```csharp
public class InsufficientFundsException : Exception
{
    public decimal Requested { get; }
    public decimal Available { get; }

    public InsufficientFundsException(decimal requested, decimal available)
        : base($"Cannot withdraw {requested:C}; only {available:C} available.")
    {
        Requested = requested;
        Available = available;
    }
}
```

## when filters

```csharp
catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
{
    Console.WriteLine("Resource not found.");
}
```

## IDisposable and using

`using` ensures `Dispose` runs even if an exception occurs:

```csharp
using var stream = File.OpenRead("data.txt");
// stream disposed at end of scope
```

`using` is syntactic sugar for try/finally around `Dispose()`.

## Best practices

| Do | Don't |
|----|-------|
| Catch specific exceptions | Catch `Exception` unless rethrowing or top-level handler |
| Log and add context | Swallow exceptions silently |
| Use `using` for disposable resources | Rely on finalizers for cleanup |
| Fail fast on programmer errors | Use exceptions for routine branching |
| Document exceptions on public APIs | Throw for every validation (use `Try` methods too) |

## Key takeaways

- **try/catch/finally** handles runtime errors
- Catch specific types first; use `when` for filters
- **Throw** meaningful exceptions; **rethrow** with `throw;`
- Custom exceptions add domain context
- **`using`** disposes resources reliably

> **Sample project:** [`samples/ch13-exceptions`](../samples/ch13-exceptions/)

## Exercises

1. Write `SafeParseInt(string input, int defaultValue)` without throwing.
2. Create `BankAccount.Withdraw` that throws `InsufficientFundsException` on overdraft.
3. Build a file reader that catches `FileNotFoundException` and returns an empty list.
4. Add a `when` filter that catches `ArgumentException` only when `ParamName` is `"email"`.

---

**Previous:** [Chapter 12: LINQ](12-linq.md) · **Next:** [Chapter 14: Delegates, Events, and Lambdas](14-delegates-events-lambdas.md)
