# Chapter 4: Control Flow

Programs need to make decisions and repeat work. This chapter covers conditionals, loops, and the `switch` statement — including modern pattern matching.

## If / else

```csharp
int score = 85;

if (score >= 90)
{
    Console.WriteLine("A");
}
else if (score >= 80)
{
    Console.WriteLine("B");
}
else if (score >= 70)
{
    Console.WriteLine("C");
}
else
{
    Console.WriteLine("F");
}
```

C# does not treat non-zero values as truthy. Only `bool` expressions are allowed in conditions:

```csharp
if (count) { }        // Compile error
if (count > 0) { }    // Correct
```

### Ternary operator

For simple assignments, use the conditional expression:

```csharp
string status = score >= 60 ? "Pass" : "Fail";
```

## Switch statements

The classic `switch` matches a value against cases:

```csharp
string day = "Monday";

switch (day)
{
    case "Saturday":
    case "Sunday":
        Console.WriteLine("Weekend");
        break;
    case "Monday":
        Console.WriteLine("Start of work week");
        break;
    default:
        Console.WriteLine("Midweek");
        break;
}
```

Every case must end with `break`, `return`, or `throw` (unless it falls through to another case intentionally).

## Switch expressions (modern C#)

A more concise form that returns a value:

```csharp
string day = "Monday";

string mood = day switch
{
    "Saturday" or "Sunday" => "Relaxed",
    "Monday" => "Motivated",
    _ => "Focused"          // _ is the discard pattern (default)
};
```

Switch expressions are used heavily in modern C# code. They work well with pattern matching (Chapter 16).

## Relational patterns

C# supports range patterns in switches:

```csharp
int temperature = 22;

string advice = temperature switch
{
    < 0 => "Freezing",
    >= 0 and < 15 => "Cold",
    >= 15 and < 25 => "Comfortable",
    >= 25 => "Hot"
};
```

## The for loop

Use `for` when you know how many iterations you need:

```csharp
for (int i = 0; i < 5; i++)
{
    Console.WriteLine($"Iteration {i}");
}
```

All three parts are optional:

```csharp
int i = 0;
for (; i < 5; i++) { }
for (;; ) { break; }   // infinite loop with break
```

## The while loop

Executes while a condition is true:

```csharp
int count = 0;

while (count < 5)
{
    Console.WriteLine(count);
    count++;
}
```

Use `while` when the number of iterations is unknown upfront.

## The do-while loop

Like `while`, but the body runs at least once:

```csharp
int input;

do
{
    Console.Write("Enter a positive number: ");
    input = int.Parse(Console.ReadLine()!);
} while (input <= 0);
```

## The foreach loop

Iterates over any collection that implements `IEnumerable<T>`:

```csharp
string[] fruits = ["apple", "banana", "cherry"];

foreach (string fruit in fruits)
{
    Console.WriteLine(fruit);
}
```

`foreach` is read-only in the sense that you cannot modify the collection during iteration (without an exception). Use a `for` loop if you need the index:

```csharp
for (int i = 0; i < fruits.Length; i++)
{
    Console.WriteLine($"{i}: {fruits[i]}");
}
```

## break and continue

```csharp
for (int i = 0; i < 10; i++)
{
    if (i == 3) continue;   // skip this iteration
    if (i == 7) break;      // exit the loop
    Console.WriteLine(i);
}
```

`break` exits the innermost loop or switch. `continue` skips to the next iteration.

## Nested loops

```csharp
for (int row = 1; row <= 3; row++)
{
    for (int col = 1; col <= 3; col++)
    {
        Console.Write($"({row},{col}) ");
    }
    Console.WriteLine();
}
```

Be mindful of performance with deeply nested loops over large collections.

## Pattern matching in if

Modern C# lets you match types and properties in `if`:

```csharp
object value = "hello";

if (value is string s)
{
    Console.WriteLine($"String of length {s.Length}");
}
```

This combines a type check and variable assignment in one step.

## Common pitfalls

**Assignment in conditions.** Use `==` for comparison, not `=`:

```csharp
if (x = 5) { }    // Compile error in C# (unlike C/C++)
if (x == 5) { }   // Correct
```

**Off-by-one errors.** `for (int i = 0; i < n; i++)` runs `n` times with indices `0` to `n-1`.

**Infinite loops.** Ensure your `while` condition eventually becomes false, or use `break`.

**Modifying a collection during foreach.** Adding or removing items while iterating throws `InvalidOperationException`. Collect changes separately or iterate backward with a `for` loop.

## Key takeaways

- `if/else` handles branching; ternary expressions work for simple cases
- Prefer **switch expressions** over classic `switch` when returning a value
- `for` for counted loops, `while`/`do-while` for conditional loops, `foreach` for collections
- `break` exits a loop; `continue` skips to the next iteration
- Pattern matching integrates with both `switch` and `if`

> **Sample project:** See [`samples/ch04-control-flow`](../samples/ch04-control-flow/) for FizzBuzz, longest string, and sum/average examples.

## Exercises

1. Write a program that prints FizzBuzz: for numbers 1–100, print "Fizz" if divisible by 3, "Buzz" if divisible by 5, "FizzBuzz" if both, otherwise the number.
2. Rewrite FizzBuzz using a switch expression on a tuple: `(i % 3 == 0, i % 5 == 0)`.
3. Write a `foreach` loop that finds the longest string in an array and prints it.
4. Ask the user for numbers until they enter 0, then print the sum and average.

---

**Previous:** [Chapter 3: Types and Variables](03-types-and-variables.md) · **Next:** [Chapter 5: Methods and Parameters](05-methods-and-parameters.md)
