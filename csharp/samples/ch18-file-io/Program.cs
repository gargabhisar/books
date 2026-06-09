// Chapter 18: File I/O and Serialization
// Run: dotnet run --project ch18-file-io

using System.Text.Json;

string dataDir = Path.Combine(AppContext.BaseDirectory, "data");
Directory.CreateDirectory(dataDir);

string jsonPath = Path.Combine(dataDir, "user.json");
string logPath = Path.Combine(dataDir, "app.log");

var user = new User(1, "Alice", "alice@example.com");

var options = new JsonSerializerOptions { WriteIndented = true };

string json = JsonSerializer.Serialize(user, options);
await File.WriteAllTextAsync(jsonPath, json);
Console.WriteLine($"Wrote {jsonPath}");
Console.WriteLine(json);

string loaded = await File.ReadAllTextAsync(jsonPath);
User? restored = JsonSerializer.Deserialize<User>(loaded);
Console.WriteLine($"Restored: {restored?.Name} ({restored?.Email})");

await File.AppendAllTextAsync(logPath, $"{DateTime.Now:u} Application started\n");
await File.AppendAllTextAsync(logPath, $"{DateTime.Now:u} User saved: {user.Name}\n");

Console.WriteLine();
Console.WriteLine("=== Log contents ===");
string[] lines = await File.ReadAllLinesAsync(logPath);
foreach (string line in lines)
    Console.WriteLine($"  {line}");

Console.WriteLine();
Console.WriteLine($"Full path: {Path.GetFullPath(jsonPath)}");
