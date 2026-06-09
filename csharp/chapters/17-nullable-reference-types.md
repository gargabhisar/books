# Chapter 17: Nullable Reference Types

Reference types (`string`, arrays, classes) can be `null`. For decades, C# did not warn when you dereferenced a possible null. **Nullable reference types (NRT)** add compile-time warnings to catch `NullReferenceException` before runtime.

## Enabling NRT

Modern projects enable it in `.csproj`:

```xml
<Nullable>enable</Nullable>
```

Now the compiler tracks nullability:

```csharp
string name = null;     // Warning: null assignment to non-nullable
string? maybe = null;   // OK — explicitly nullable
```

## Non-nullable vs nullable

| Annotation | Meaning |
|------------|---------|
| `string` | Should never be null |
| `string?` | May be null |

```csharp
void PrintLength(string text)
{
    Console.WriteLine(text.Length);   // text must not be null
}

void PrintSafe(string? text)
{
    if (text is null)
    {
        Console.WriteLine("(empty)");
        return;
    }
    Console.WriteLine(text.Length);   // flow analysis knows text is not null
}
```

The compiler performs **flow analysis**: after a null check, it treats the variable as non-nullable in that branch.

## Null-forgiving operator !

Tell the compiler you know better (use sparingly):

```csharp
string config = GetConfig()!;   // suppress warning
```

Overusing `!` defeats the purpose of NRT.

## Null operators

```csharp
string? name = GetName();

string display = name ?? "Guest";           // coalesce
name ??= "Default";                         // assign if null

int? length = name?.Length;                 // null-conditional
string? upper = name?.ToUpper();            // short-circuits to null

string definite = name!;                    // forgive (dangerous if wrong)
```

## Annotating APIs

Public libraries should annotate honestly:

```csharp
public class UserService
{
    public User? FindById(int id) => _users.GetValueOrDefault(id);

    public User GetById(int id) =>
        FindById(id) ?? throw new KeyNotFoundException($"User {id} not found.");
}
```

`FindById` returns nullable — user might not exist. `GetById` guarantees non-null or throws.

## Migration tips

- Enable NRT on new projects immediately
- Fix warnings file by file in existing codebases
- Use `?` on parameters that accept null
- Add guards or throw `ArgumentNullException` at public API boundaries
- Avoid blanket `!` suppression

## Key takeaways

- **NRT** adds compile-time null checks for reference types
- `string` = non-nullable; `string?` = nullable
- Flow analysis understands `if (x is null)` guards
- Use `??`, `?.`, and proper annotations instead of `!`
- Honest API annotations help callers and static analysis

> **Sample project:** [`samples/ch17-nullable`](../samples/ch17-nullable/)

## Exercises

1. Fix warnings in a method that accepts `string? email` and prints the domain part.
2. Write `string OrDefault(string? value, string fallback)` using `??`.
3. Annotate a `Find` method that returns `null` when not found.
4. Identify three places in your code where `?.` simplifies null checks.

---

**Previous:** [Chapter 16: Records, Tuples, and Pattern Matching](16-records-tuples-patterns.md) · **Next:** [Chapter 18: File I/O and Serialization](18-file-io-and-serialization.md)
