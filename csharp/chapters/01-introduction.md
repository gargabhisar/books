# Chapter 1: Introduction to C# and .NET

## What is C#?

C# (pronounced "see sharp") is a modern, object-oriented programming language developed by Microsoft. It is designed to be:

- **Type-safe** — the compiler catches many errors before your program runs
- **Expressive** — concise syntax for common patterns
- **Versatile** — used for web apps, desktop software, games, cloud services, and mobile apps

C# has evolved steadily since its release in 2000. Today's C# supports functional patterns, async programming, and language features that reduce boilerplate without sacrificing clarity.

## What is .NET?

C# does not run in isolation. It runs on **.NET** — a free, cross-platform runtime and framework.

Think of the relationship this way:

```
Your C# code  →  compiled to IL  →  runs on .NET runtime (CLR)
```

| Term | Meaning |
|------|---------|
| **.NET SDK** | Tools to build and run apps (`dotnet` CLI, compilers) |
| **.NET Runtime** | Executes your compiled application |
| **Base Class Library (BCL)** | Built-in APIs: files, networking, collections, etc. |
| **Frameworks** | ASP.NET Core (web), EF Core (data), MAUI (mobile/desktop) |

.NET runs on Windows, macOS, and Linux. The same C# project can be developed and deployed across all three.

## Why learn C#?

**Strong tooling.** Visual Studio and Visual Studio Code provide excellent IntelliSense, debugging, and refactoring support.

**Large ecosystem.** NuGet hosts hundreds of thousands of packages. Enterprise adoption is widespread.

**One language, many targets.** With .NET you can build:

- REST APIs and web applications (ASP.NET Core)
- Background services and workers
- Desktop apps (WPF, WinForms, MAUI)
- Games (Unity uses C# as its primary scripting language)
- Cloud-native microservices (Azure, containers, Kubernetes)

**Modern language design.** Features like records, pattern matching, nullable reference types, and top-level statements keep C# competitive with newer languages.

## How C# compares to other languages

If you know **Java**, C# will feel familiar: classes, interfaces, garbage collection, and similar syntax. C# has evolved faster in recent years (records, `async`/`await`, LINQ).

If you know **Python**, you'll notice C# is statically typed and compiled. You trade some brevity for compile-time safety and performance.

If you know **JavaScript/TypeScript**, C# offers a similar progression from loose to strict typing. The .NET web stack (ASP.NET Core) is a common destination for full-stack developers.

## The compilation model

C# source code (`.cs` files) is compiled into **Intermediate Language (IL)**. At runtime, the **Common Language Runtime (CLR)** compiles IL to native machine code via **JIT (Just-In-Time)** compilation.

This two-step process enables:

- Cross-platform deployment (same IL, different runtimes)
- Optimizations based on actual runtime behavior
- Language interoperability (other .NET languages compile to the same IL)

For deployment, you can also use **Native AOT** (Ahead-of-Time compilation) to produce a standalone native executable with faster startup — useful for CLI tools and microservices.

## A first look at C#

Don't worry if you don't understand every detail yet. This is just a preview:

```csharp
// Top-level program (.NET 6+)
using System;

string[] names = ["Alice", "Bob", "Carol"];

foreach (string name in names)
{
    Console.WriteLine($"Hello, {name}!");
}
```

Notice:

- `string[]` declares an array of strings
- `["Alice", "Bob", "Carol"]` is a collection expression (modern C# syntax)
- `$"Hello, {name}!"` is a string interpolation expression
- `Console.WriteLine` writes to the terminal

You'll write and run code like this in Chapter 2.

## The .NET project model

Modern .NET uses a simple project file (`.csproj`):

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
  </PropertyGroup>
</Project>
```

The `dotnet` CLI creates, builds, and runs projects:

```bash
dotnet new console -n HelloApp
cd HelloApp
dotnet run
```

No manual compiler invocations. No complex build scripts for simple apps.

## What this book covers

| Part | Topics |
|------|--------|
| **I — Foundations** | Syntax, types, control flow, methods |
| **II — OOP** | Classes, inheritance, interfaces |
| **III — Data** | Collections, generics, LINQ |
| **IV — Modern C#** | Exceptions, async, records, patterns |
| **V — Applications** | I/O, DI, web APIs |

We focus on language fundamentals first, then move to patterns you'll use in real .NET projects.

## Key takeaways

- **C#** is the language; **.NET** is the platform that runs your code
- C# is statically typed, object-oriented, and actively evolving
- The `dotnet` CLI and `.csproj` files are the standard way to build apps
- .NET is cross-platform and supports many application types

## Exercises

1. Visit [https://dotnet.microsoft.com/download](https://dotnet.microsoft.com/download) and install the .NET SDK if you haven't already. Run `dotnet --version` in your terminal.
2. In one sentence each, explain the difference between the **SDK** and the **runtime**.
3. Name three types of applications you can build with C# and .NET.

---

**Next:** [Chapter 2: Getting Started](02-getting-started.md)
