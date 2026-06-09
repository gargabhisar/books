// Chapter 17: Nullable Reference Types
// Run: dotnet run --project ch17-nullable

string? maybeName = GetName(1);
string? missing = GetName(99);

Console.WriteLine(FormatGreeting(maybeName));
Console.WriteLine(FormatGreeting(missing));
Console.WriteLine(FormatGreeting(null));

Console.WriteLine();

string domain = GetEmailDomain("alice@example.com");
Console.WriteLine($"Domain: {domain}");

try
{
    GetEmailDomain("not-an-email");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Invalid email: {ex.Message}");
}

Console.WriteLine();

string[] lines = ["hello", "", "world", null!, "  "];
foreach (string? line in lines)
    Console.WriteLine($"  > {OrDefault(line?.Trim(), "(blank)")}");

static string? GetName(int id) => id switch
{
    1 => "Alice",
    2 => "Bob",
    _ => null
};

static string FormatGreeting(string? name)
{
    if (name is null)
        return "Hello, guest!";
    return $"Hello, {name}!";
}

static string GetEmailDomain(string email)
{
    ArgumentException.ThrowIfNullOrWhiteSpace(email);
    int at = email.IndexOf('@');
    if (at < 1 || at == email.Length - 1)
        throw new ArgumentException("Invalid email format.", nameof(email));
    return email[(at + 1)..];
}

static string OrDefault(string? value, string fallback) => value ?? fallback;
