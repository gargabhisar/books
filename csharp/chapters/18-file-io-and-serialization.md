# Chapter 18: File I/O and Serialization

Applications persist data — configuration files, logs, user documents, API payloads. C# provides rich **file I/O** APIs and **serialization** to convert objects to JSON, XML, or binary formats.

## Path and directory helpers

```csharp
string combined = Path.Combine("data", "users", "alice.json");
string fileName = Path.GetFileName(combined);       // alice.json
string extension = Path.GetExtension(combined);     // .json
bool exists = File.Exists(combined);
bool dirExists = Directory.Exists("data");
```

Use `Path.Combine` instead of string concatenation — it handles platform-specific separators.

## Reading and writing text

```csharp
// One-shot operations
await File.WriteAllTextAsync("notes.txt", "Hello, file!");
string content = await File.ReadAllTextAsync("notes.txt");

// Line by line
string[] lines = await File.ReadAllLinesAsync("log.txt");
await File.AppendAllTextAsync("log.txt", $"{DateTime.Now}: started\n");
```

## Streams for large files

```csharp
await using var stream = File.OpenRead("large.bin");
using var reader = new StreamReader(stream);

string? line;
while ((line = await reader.ReadLineAsync()) is not null)
    Console.WriteLine(line);
```

`StreamReader` / `StreamWriter` buffer I/O. `FileStream` gives low-level byte access.

## JSON serialization

`System.Text.Json` is the modern default:

```csharp
using System.Text.Json;

public record User(int Id, string Name, string Email);

var user = new User(1, "Alice", "alice@example.com");

// Serialize
string json = JsonSerializer.Serialize(user, new JsonSerializerOptions
{
    WriteIndented = true
});
await File.WriteAllTextAsync("user.json", json);

// Deserialize
string loaded = await File.ReadAllTextAsync("user.json");
User? restored = JsonSerializer.Deserialize<User>(loaded);
```

### Common JsonSerializerOptions

| Option | Purpose |
|--------|---------|
| `WriteIndented` | Pretty-print JSON |
| `PropertyNamingPolicy = JsonNamingPolicy.CamelCase` | camelCase property names |
| `PropertyNameCaseInsensitive` | Flexible deserialization |

### Attributes

```csharp
public record Product(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    string? Description
);
```

## Working with configuration

```csharp
var settings = new Dictionary<string, string>
{
    ["Theme"] = "Dark",
    ["Language"] = "en"
};

string configJson = JsonSerializer.Serialize(settings);
await File.WriteAllTextAsync("appsettings.json", configJson);
```

ASP.NET Core reads `appsettings.json` automatically (Chapter 20).

## Error handling

```csharp
try
{
    string text = await File.ReadAllTextAsync(path);
}
catch (FileNotFoundException)
{
    Console.WriteLine("File not found.");
}
catch (UnauthorizedAccessException)
{
    Console.WriteLine("Access denied.");
}
```

Combine with `Path` validation and `Directory.CreateDirectory` before writing.

## Key takeaways

- Use `Path.Combine` and `File`/`Directory` static methods for file system work
- Prefer **async** I/O (`ReadAllTextAsync`) in server and UI apps
- **Streams** suit large files; one-shot methods suit small files
- **System.Text.Json** serializes and deserializes objects to JSON
- Handle `FileNotFoundException` and permission errors explicitly

> **Sample project:** [`samples/ch18-file-io`](../samples/ch18-file-io/)

## Exercises

1. Write a program that copies one text file to another line by line.
2. Serialize a `List<Product>` to JSON and deserialize it back.
3. Build a simple logger that appends timestamped lines to `app.log`.
4. Configure `JsonSerializerOptions` for camelCase and pretty printing.

---

**Previous:** [Chapter 17: Nullable Reference Types](17-nullable-reference-types.md) · **Next:** [Chapter 19: Dependency Injection](19-dependency-injection.md)
