# Chapter 3: Types and Variables

## Static typing

C# is **statically typed**: every variable has a type known at compile time. The compiler verifies that you use values correctly before the program runs.

```csharp
int age = 30;
age = "thirty";   // Compile error: cannot assign string to int
```

This catches bugs early. The trade-off is you must be explicit about types — though C# offers **type inference** to reduce repetition.

## Value types vs. reference types

C# types fall into two broad categories:

| Category | Stored on | Examples | Default if uninitialized |
|----------|-----------|----------|--------------------------|
| **Value types** | Stack (usually) | `int`, `double`, `bool`, `char`, structs | Zero / `false` |
| **Reference types** | Heap | `string`, arrays, classes | `null` |

**Value types** hold their data directly. Assigning copies the value:

```csharp
int a = 10;
int b = a;
b = 20;
// a is still 10
```

**Reference types** hold a reference (pointer) to data on the heap. Assigning copies the reference:

```csharp
int[] arr1 = [1, 2, 3];
int[] arr2 = arr1;
arr2[0] = 99;
// arr1[0] is also 99 — both refer to the same array
```

You'll explore this distinction deeply when we cover classes in Chapter 6.

## Built-in numeric types

| Type | Size | Range / Notes |
|------|------|---------------|
| `int` | 32-bit | -2.1B to 2.1B. Default choice for integers. |
| `long` | 64-bit | Larger integers. Suffix: `100L` |
| `short` | 16-bit | Rarely used directly |
| `byte` | 8-bit | 0 to 255. Unsigned binary data. |
| `float` | 32-bit | 7 digits precision. Suffix: `3.14f` |
| `double` | 64-bit | 15–16 digits. Default for decimals. |
| `decimal` | 128-bit | 28–29 digits. Financial calculations. Suffix: `99.99m` |

```csharp
int count = 42;
double price = 19.99;
decimal tax = 0.0825m;
long population = 8_000_000_000L;   // underscores for readability
```

Use `decimal` for money. Use `double` for science and graphics. Use `int` for counting.

## Boolean and character types

```csharp
bool isActive = true;
char grade = 'A';       // single Unicode character (16-bit)
```

Strings are reference types, not primitive value types — but they're used so often they feel built-in:

```csharp
string message = "Hello";
string empty = string.Empty;
string multiline = """
    Line one
    Line two
    """;
```

The `"""..."""` syntax is a **raw string literal** — convenient for multi-line text without escape sequences.

## Type inference with `var`

When the type is obvious from the right-hand side, use `var`:

```csharp
var name = "Alice";        // inferred as string
var count = 42;            // inferred as int
var items = new List<int>(); // inferred as List<int>
```

`var` is resolved at compile time — it's not dynamic typing. These are equivalent:

```csharp
string name = "Alice";
var name = "Alice";
```

Use `var` when it improves readability. Use explicit types when it helps clarity (e.g., `decimal total` for financial code).

## Constants and readonly

**Constants** are compile-time values that never change:

```csharp
const double Pi = 3.14159;
const int MaxRetries = 3;
```

**Readonly** fields are set once at runtime (often in a constructor):

```csharp
public class Config
{
    public readonly string Environment;

    public Config(string env) => Environment = env;
}
```

Use `const` for true constants. Use `readonly` for values determined at startup.

## Casting and conversion

### Implicit conversion

Smaller types convert to larger types automatically:

```csharp
int i = 100;
long l = i;       // OK: int fits in long
double d = i;     // OK: int fits in double
```

### Explicit casting

Going the other direction requires a cast — data may be lost:

```csharp
double d = 9.7;
int i = (int)d;   // i = 9 (truncated, not rounded)
```

### Conversion methods

```csharp
string input = "42";
int number = int.Parse(input);
int safe = int.TryParse(input, out int result) ? result : 0;
```

Prefer `TryParse` over `Parse` when input might be invalid — it avoids exceptions for expected failure cases.

## Strings in depth

```csharp
string first = "Hello";
string second = "World";
string combined = first + " " + second;           // concatenation
string interpolated = $"{first}, {second}!";    // preferred
string raw = $"C:\\Users\\{name}\\Documents";    // escape in regular strings
```

Useful string members:

```csharp
"hello".ToUpper();              // "HELLO"
"  trim  ".Trim();               // "trim"
"a,b,c".Split(',');             // ["a", "b", "c"]
string.Join("-", ["a", "b"]);   // "a-b"
"hello".Contains("ell");        // true
"hello".StartsWith("he");       // true
```

Strings are **immutable** — methods return new strings rather than modifying the original.

## Operators

### Arithmetic

```csharp
int a = 10, b = 3;
a + b   // 13
a - b   // 7
a * b   // 30
a / b   // 3 (integer division)
a % b   // 1 (remainder)
```

For real division, use at least one `double`:

```csharp
double result = 10.0 / 3;   // 3.333...
```

### Comparison

```csharp
a == b    // false
a != b    // true
a > b     // true
a <= b    // false
```

### Logical

```csharp
bool x = true, y = false;
x && y    // false (AND)
x || y    // true (OR)
!x        // false (NOT)
```

Short-circuit evaluation: `&&` and `||` skip the right operand when the result is already determined.

## The `??` and `??=` operators

```csharp
string? name = null;
string display = name ?? "Guest";   // "Guest"

name ??= "Default";   // assign only if name is null
```

## Key takeaways

- C# is statically typed — the compiler enforces type rules
- Value types copy data; reference types copy references
- Use `int`, `double`, `decimal`, `bool`, `string` for everyday work
- `var` infers types at compile time
- Prefer `TryParse` for safe string-to-number conversion
- Strings are immutable; use interpolation for formatting

> **Sample project:** See [`samples/ch03-types`](../samples/ch03-types/) for product pricing and temperature conversion.

## Exercises

1. Declare variables for a product: name (`string`), price (`decimal`), quantity (`int`). Print the total cost.
2. Write code that parses a user's age from a string input. Handle invalid input gracefully with `TryParse`.
3. Given `double celsius = 25.0`, convert to Fahrenheit using `F = C * 9/5 + 32` and print the result. What happens if you use only `int` variables?

---

**Previous:** [Chapter 2: Getting Started](02-getting-started.md) · **Next:** [Chapter 4: Control Flow](04-control-flow.md)
