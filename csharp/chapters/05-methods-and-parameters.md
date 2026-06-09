# Chapter 5: Methods and Parameters

Methods are how you organize C# code into reusable, named units. Every program you've written so far uses methods — `Console.WriteLine` is a method call. This chapter shows you how to define your own.

## Methods as building blocks

A **method** is a named block of code that performs a task. Good methods do one thing well, have clear inputs and outputs, and can be tested independently.

```csharp
static int Add(int a, int b)
{
    return a + b;
}

int result = Add(3, 5);   // 8
```

Without methods, you'd copy the same logic everywhere. With methods, you write it once and call it many times.

## Method anatomy

```csharp
[access modifier] [static] returnType MethodName(parameterList)
{
    // body
}
```

| Part | Example | Notes |
|------|---------|-------|
| Access modifier | `public`, `private` | Controls visibility (Chapter 6) |
| `static` | `static void Run()` | Belongs to the type, not an instance |
| Return type | `int`, `string`, `void` | `void` means no return value |
| Name | `CalculateTax` | PascalCase by convention |
| Parameters | `(decimal amount, decimal rate)` | Inputs to the method |
| Body | `{ return amount * rate; }` | Implementation |

A complete example:

```csharp
static decimal CalculateTax(decimal amount, decimal rate)
{
    return amount * rate;
}

decimal tax = CalculateTax(100m, 0.08m);   // 8.00
```

## Return values

Use `return` to send a value back to the caller:

```csharp
static string GetGrade(int score)
{
    if (score >= 90) return "A";
    if (score >= 80) return "B";
    if (score >= 70) return "C";
    return "F";
}
```

`void` methods don't return anything. You can use a bare `return;` to exit early:

```csharp
static void PrintPositive(int n)
{
    if (n <= 0) return;
    Console.WriteLine(n);
}
```

## Parameters

Parameters are variables listed in the method signature. When you call the method, you pass **arguments** that match those parameters.

```csharp
static void Greet(string name)   // parameter: name
{
    Console.WriteLine($"Hello, {name}!");
}

Greet("Alice");   // argument: "Alice"
```

### Pass by value (default)

Value types are copied when passed to a method:

```csharp
static void Increment(int x)
{
    x++;
}

int n = 5;
Increment(n);
// n is still 5 — the method received a copy
```

The method cannot change the caller's variable. This is usually what you want — it prevents unexpected side effects.

### Pass by reference with `ref`

Use `ref` when the method needs to modify the caller's variable:

```csharp
static void Increment(ref int x)
{
    x++;
}

int n = 5;
Increment(ref n);
// n is now 6
```

The variable must be initialized before you pass it with `ref`.

### Output parameters with `out`

Use `out` when the method needs to return more than one value, or when a method computes a result but also returns success/failure:

```csharp
static bool TryDivide(int a, int b, out int result)
{
    if (b == 0)
    {
        result = 0;
        return false;
    }

    result = a / b;
    return true;
}

if (TryDivide(10, 2, out int quotient))
{
    Console.WriteLine($"Result: {quotient}");   // 5
}
```

With `out`, the caller does not need to initialize the variable first. The method **must** assign it before returning.

### `ref` vs `out`

| Keyword | Caller must initialize? | Method must assign? | Typical use |
|---------|-------------------------|---------------------|-------------|
| `ref` | Yes | No (but can modify) | Modify existing value |
| `out` | No | Yes | Return extra value + status |

### Optional parameters

Provide default values for parameters that callers can omit:

```csharp
static void Greet(string name, string greeting = "Hello")
{
    Console.WriteLine($"{greeting}, {name}!");
}

Greet("Alice");                    // Hello, Alice!
Greet("Bob", "Good morning");      // Good morning, Bob!
```

Optional parameters must come after required parameters.

### Named arguments

Callers can specify arguments by name, in any order:

```csharp
Greet(name: "Carol", greeting: "Hi");
Greet(greeting: "Hey", name: "Dave");
```

Named arguments are useful when a method has many optional parameters.

### `params` — variable argument lists

Accept any number of arguments of the same type:

```csharp
static int Sum(params int[] numbers)
{
    int total = 0;
    foreach (int n in numbers)
        total += n;
    return total;
}

Sum(1, 2, 3);          // 6
Sum(10, 20, 30, 40);   // 100
Sum();                 // 0
```

The compiler wraps the arguments in an array. You can also pass an array directly:

```csharp
int[] values = [1, 2, 3];
Sum(values);
```

Only one `params` parameter is allowed, and it must be the last parameter in the list.

## Expression-bodied methods

For simple one-line methods, use the `=>` syntax:

```csharp
static double ToFahrenheit(double celsius) => celsius * 9 / 5 + 32;

static bool IsEven(int n) => n % 2 == 0;

static string GetInitials(string first, string last) =>
    $"{first[0]}{last[0]}".ToUpper();
```

Expression-bodied methods work for both `static` and instance methods, and for properties too (Chapter 9).

## Method overloading

**Overloading** means defining multiple methods with the same name but different parameter lists:

```csharp
static int Add(int a, int b) => a + b;

static double Add(double a, double b) => a + b;

static int Add(int a, int b, int c) => a + b + c;
```

The compiler picks the best match based on the argument types and count at **compile time**:

```csharp
Add(1, 2);        // calls int Add(int, int)
Add(1.5, 2.5);    // calls double Add(double, double)
Add(1, 2, 3);     // calls int Add(int, int, int)
```

Overloading is resolved by signature — return type alone is not enough to overload:

```csharp
// Compile error: duplicate signature
static int Parse(string s) => int.Parse(s);
static double Parse(string s) => double.Parse(s);
```

### Overloading best practices

- Overload when the same operation applies to different types (`Add(int)`, `Add(double)`)
- Prefer optional parameters or `params` over many similar overloads when the logic is the same
- Don't overload just to change return type — use different method names instead

## Static vs instance methods

**Static methods** belong to the class itself. You call them on the type:

```csharp
static int Max(int a, int b) => a > b ? a : b;

int bigger = Max(10, 20);
```

**Instance methods** belong to an object. You call them on an instance (Chapter 6):

```csharp
var person = new Person();
person.Introduce();   // instance method
```

Use `static` for utility functions that don't need object state (like `Math.Max`). Use instance methods when behavior depends on an object's data.

## Local functions

You can define a method inside another method (C# 7+):

```csharp
static int Factorial(int n)
{
    return Fact(n);

    int Fact(int x)
    {
        if (x <= 1) return 1;
        return x * Fact(x - 1);
    }
}
```

Local functions are useful when:

- A helper is only needed inside one method
- You want to keep the helper private to that scope
- Recursive logic is clearer with a nested function

Local functions can access variables from the enclosing method (closures):

```csharp
static int CountVowels(string text)
{
    char[] vowels = ['a', 'e', 'i', 'o', 'u'];

    bool IsVowel(char c) =>
        vowels.Contains(char.ToLower(c));

    int count = 0;
    foreach (char c in text)
        if (IsVowel(c)) count++;
    return count;
}
```

## XML documentation comments

Document public APIs with `///` comments. Visual Studio and VS Code show these in IntelliSense:

```csharp
/// <summary>
/// Converts Celsius to Fahrenheit.
/// </summary>
/// <param name="celsius">Temperature in Celsius.</param>
/// <returns>Temperature in Fahrenheit.</returns>
static double ToFahrenheit(double celsius) => celsius * 9 / 5 + 32;
```

This is optional for learning projects but essential for libraries and team codebases.

## Putting it together

Here's a small program that uses several concepts from this chapter:

```csharp
static void Main()
{
    PrintStats("Scores", 85, 92, 78, 95, 88);
}

static void PrintStats(string label, params int[] values)
{
    Console.WriteLine($"--- {label} ---");
    Console.WriteLine($"Count:  {values.Length}");
    Console.WriteLine($"Sum:    {Sum(values)}");
    Console.WriteLine($"Average: {Average(values):F1}");
    Console.WriteLine($"Max:    {Max(values)}");
}

static int Sum(int[] numbers)
{
    int total = 0;
    foreach (int n in numbers) total += n;
    return total;
}

static double Average(int[] numbers) => (double)Sum(numbers) / numbers.Length;

static int Max(int[] numbers)
{
    int max = numbers[0];
    foreach (int n in numbers)
        if (n > max) max = n;
    return max;
}
```

Runnable version: [`samples/ch05-methods`](../samples/ch05-methods/).

## Common pitfalls

**Modifying a value type without `ref`.** If you need to change the caller's variable, use `ref` or return the new value instead.

**Too many `out` parameters.** If a method needs to return many values, consider returning a tuple or a small record (Chapter 16).

**Overloading ambiguity.** If the compiler can't pick a single best overload, you get a compile error. Cast arguments to make the intent clear.

**`params` with other overloads.** The compiler may prefer a non-params overload when argument types match exactly.

## Key takeaways

- Methods organize code into reusable, named units with parameters and return values
- Value types are passed by copy; use `ref` to modify the caller's variable, `out` to return extra values
- Optional, named, and `params` parameters add flexibility to method calls
- Overloading lets one method name work with different parameter lists
- Use `static` for utility methods; instance methods belong to objects (Chapter 6)
- Local functions keep helpers scoped to a single method

## Exercises

1. Write a method `static bool IsPrime(int n)` that returns `true` if `n` is prime.
2. Write `static (int min, int max) MinMax(params int[] values)` using a tuple return (preview of Chapter 16).
3. Overload a `FormatCurrency` method for `decimal` and `double` inputs.
4. Rewrite the `Factorial` example using an expression-bodied local function.
5. Run the sample project in `samples/ch05-methods` and add a `Min` method alongside `Max`.

---

**Previous:** [Chapter 4: Control Flow](04-control-flow.md) · **Next:** [Chapter 6: Classes and Objects](06-classes-and-objects.md)
