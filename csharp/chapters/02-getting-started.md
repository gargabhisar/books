# Chapter 2: Getting Started

## Install the .NET SDK

Download the SDK from [https://dotnet.microsoft.com/download](https://dotnet.microsoft.com/download). Choose the latest **LTS** (Long Term Support) version unless you need a specific feature from a newer release.

Verify the installation:

```bash
dotnet --version
```

You should see something like `8.0.xxx` or `9.0.xxx`.

Check what templates are available:

```bash
dotnet new list
```

## Choose an editor

Any of these work well:

| Editor | Notes |
|--------|-------|
| **Visual Studio 2022** | Full-featured IDE on Windows. Best for large solutions. |
| **Visual Studio Code** | Lightweight, cross-platform. Install the **C# Dev Kit** extension. |
| **JetBrains Rider** | Cross-platform IDE (paid, with free trial). |

This book is editor-agnostic. All examples use the `dotnet` CLI.

## Create your first project

Open a terminal and run:

```bash
dotnet new console -n HelloCSharp
cd HelloCSharp
```

This creates a folder with:

```
HelloCSharp/
├── HelloCSharp.csproj
└── Program.cs
```

Open `Program.cs`. In .NET 6+, the default template uses **top-level statements** — code without an explicit `Main` method or class wrapper:

```csharp
// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
```

Run it:

```bash
dotnet run
```

Output:

```
Hello, World!
```

## Understanding the project file

`HelloCSharp.csproj` describes your project:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
</Project>
```

| Setting | Purpose |
|---------|---------|
| `OutputType` | `Exe` = console app; `Library` = class library |
| `TargetFramework` | Which .NET version to target |
| `ImplicitUsings` | Auto-imports common namespaces (`System`, `System.Linq`, etc.) |
| `Nullable` | Enables nullable reference type warnings |

## The classic structure (for reference)

Before top-level statements, every C# program looked like this:

```csharp
using System;

namespace HelloCSharp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
```

Both forms compile to the same thing. Top-level statements reduce ceremony for small programs. Larger projects typically use explicit namespaces and classes.

## Modify the program

Replace the contents of `Program.cs` with:

```csharp
Console.Write("What is your name? ");
string name = Console.ReadLine() ?? "stranger";

Console.WriteLine($"Welcome to C#, {name}!");
```

Run again:

```bash
dotnet run
```

The program now reads input and uses **string interpolation** (`$"..."`) to embed the `name` variable in the output.

### The `??` operator

`Console.ReadLine()` returns `string?` — it might be `null` if input fails. The **null-coalescing operator** `??` provides a fallback:

```csharp
string name = Console.ReadLine() ?? "stranger";
// If ReadLine() returns null, use "stranger" instead
```

You'll learn more about nullable types in Chapter 17.

## Build vs. run

```bash
dotnet build    # Compiles without running
dotnet run      # Builds (if needed) and runs
```

After `dotnet build`, compiled output goes to `bin/Debug/net8.0/`.

To create a release build:

```bash
dotnet build -c Release
```

Release builds apply optimizations and go to `bin/Release/net8.0/`.

## Add a second file

C# projects can have many `.cs` files. Add `Greeter.cs`:

```csharp
namespace HelloCSharp;

public static class Greeter
{
    public static string Greet(string name) => $"Welcome to C#, {name}!";
}
```

Update `Program.cs`:

```csharp
Console.Write("What is your name? ");
string name = Console.ReadLine() ?? "stranger";

Console.WriteLine(Greeter.Greet(name));
```

All `.cs` files in the project folder are compiled together. The `namespace HelloCSharp` in both files puts them in the same scope (file-scoped namespace syntax).

Run `dotnet run` to confirm it still works.

> **Sample project:** A runnable version lives in [`samples/ch02-hello`](../samples/ch02-hello/).

## Common CLI commands

| Command | Description |
|---------|-------------|
| `dotnet new <template>` | Create a new project |
| `dotnet build` | Compile the project |
| `dotnet run` | Build and execute |
| `dotnet test` | Run unit tests (test projects) |
| `dotnet add package <name>` | Add a NuGet package reference |
| `dotnet restore` | Download dependencies |

## Troubleshooting

**`dotnet` is not recognized.** Restart your terminal after installing the SDK. On Windows, ensure the SDK installer added dotnet to your PATH.

**Build errors after editing.** Read the error message — C# compiler errors include file name and line number. Common beginner issues: missing semicolons, mismatched braces, typos in variable names.

**Wrong .NET version.** If `TargetFramework` in `.csproj` doesn't match your installed SDK, either install the matching SDK or change the target framework.

## Key takeaways

- Use `dotnet new console` to scaffold a project
- `Program.cs` is the entry point; top-level statements are the modern default
- `dotnet run` builds and executes your app
- Multiple `.cs` files in one project compile together
- The `.csproj` file controls target framework and project settings

## Exercises

1. Create a new console project called `AboutMe` that asks for your name, age, and favorite language, then prints a short summary.
2. Add a second file with a static helper class that formats the summary string.
3. Build in Release mode and find the compiled `.exe` (Windows) or executable (macOS/Linux) in `bin/Release/`.

---

**Previous:** [Chapter 1: Introduction](01-introduction.md) · **Next:** [Chapter 3: Types and Variables](03-types-and-variables.md)
