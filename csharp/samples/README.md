# Runnable Samples

Companion code for **Learning C#**. Each project maps to a chapter and can be run independently.

## Prerequisites

[.NET 8 SDK](https://dotnet.microsoft.com/download) or later:

```bash
dotnet --version
```

## Run a sample

From this folder (`csharp/samples/`):

```bash
dotnet run --project ch02-hello
dotnet run --project ch08-interfaces
dotnet run --project ch20-web-api
```

Or open `LearningCSharp.Samples.sln` in Visual Studio / Rider and set a startup project.

Chapter 20 is a web API — after running, open the Swagger URL printed in the console (typically `https://localhost:7xxx/swagger`).

## Projects

| Project | Chapter | What it demonstrates |
|---------|---------|----------------------|
| `ch02-hello` | [Ch 2](../chapters/02-getting-started.md) | Console I/O, string interpolation, multi-file project |
| `ch03-types` | [Ch 3](../chapters/03-types-and-variables.md) | Numeric types, `decimal`, `TryParse` |
| `ch04-control-flow` | [Ch 4](../chapters/04-control-flow.md) | FizzBuzz, `foreach`, `while`, switch expressions |
| `ch05-methods` | [Ch 5](../chapters/05-methods-and-parameters.md) | `params`, `out`, optional/named args, local helpers |
| `ch06-classes` | [Ch 6](../chapters/06-classes-and-objects.md) | `BankAccount`, `Book`, `ShoppingCart`, static members, `readonly struct` |
| `ch07-inheritance` | [Ch 7](../chapters/07-inheritance-and-polymorphism.md) | `Shape` hierarchy, `virtual`/`override`, `is` pattern, `Animal` polymorphism |
| `ch08-interfaces` | [Ch 8](../chapters/08-interfaces-and-abstract-classes.md) | Abstract `Shape`, `IPaymentProcessor`, `IRepository<T>` |
| `ch09-encapsulation` | [Ch 9](../chapters/09-encapsulation-and-properties.md) | Validated `EmailAddress`, `Counter`, `init`/`required`, indexer |
| `ch10-collections` | [Ch 10](../chapters/10-arrays-and-collections.md) | `Dictionary`, `HashSet`, `Stack`, grade averages |
| `ch11-generics` | [Ch 11](../chapters/11-generics.md) | Generic `Stack<T>`, `Cache<TKey,TValue>`, constrained `Max<T>` |
| `ch12-linq` | [Ch 12](../chapters/12-linq.md) | `GroupBy`, `Where`/`OrderBy`, `yield return` primes |
| `ch13-exceptions` | [Ch 13](../chapters/13-exception-handling.md) | Custom `InsufficientFundsException`, `TryParse`, file catch |
| `ch14-delegates` | [Ch 14](../chapters/14-delegates-events-lambdas.md) | `Func` dictionary, events, closures |
| `ch15-async` | [Ch 15](../chapters/15-async-and-await.md) | `Task.WhenAll`, cancellation, `await foreach` |
| `ch16-records` | [Ch 16](../chapters/16-records-tuples-patterns.md) | Records, tuples, `switch` patterns, list patterns |
| `ch17-nullable` | [Ch 17](../chapters/17-nullable-reference-types.md) | `string?`, null guards, `??`, validation |
| `ch18-file-io` | [Ch 18](../chapters/18-file-io-and-serialization.md) | JSON serialize/deserialize, file append, `Path` |
| `ch19-dependency-injection` | [Ch 19](../chapters/19-dependency-injection.md) | `Host`, singleton/scoped services, constructor injection |
| `ch20-web-api` | [Ch 20](../chapters/20-building-a-web-api.md) | Minimal Todo API, DI, Swagger, CRUD endpoints |

## Build all

```bash
dotnet build
```
