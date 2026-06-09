// Chapter 12: LINQ
// Run: dotnet run --project ch12-linq

var orders = new List<Order>
{
    new("Alice", 100, new DateTime(2024, 1, 15)),
    new("Bob", 250, new DateTime(2024, 2, 1)),
    new("Alice", 75, new DateTime(2024, 3, 10)),
    new("Carol", 300, new DateTime(2024, 2, 20)),
    new("Bob", 50, new DateTime(2024, 3, 5)),
};

Console.WriteLine("=== Top customers by total ===");
var topCustomers = orders
    .GroupBy(o => o.Customer)
    .Select(g => new { Customer = g.Key, Total = g.Sum(o => o.Total) })
    .OrderByDescending(x => x.Total);

foreach (var c in topCustomers)
    Console.WriteLine($"  {c.Customer}: {c.Total:C}");

Console.WriteLine();

Console.WriteLine("=== Products over $50 ===");
var products = new[]
{
    new { Name = "Mouse", Price = 29.99m },
    new { Name = "Keyboard", Price = 79.99m },
    new { Name = "Monitor", Price = 299.99m },
    new { Name = "Cable", Price = 9.99m },
};

var expensive = products
    .Where(p => p.Price > 50)
    .OrderBy(p => p.Price)
    .Select(p => p.Name);

foreach (string name in expensive)
    Console.WriteLine($"  {name}");

Console.WriteLine();

Console.WriteLine("=== Primes under 50 (yield return) ===");
Console.WriteLine(string.Join(", ", GetPrimes(50)));

static IEnumerable<int> GetPrimes(int max)
{
    for (int n = 2; n <= max; n++)
    {
        if (IsPrime(n))
            yield return n;
    }
}

static bool IsPrime(int n)
{
    if (n < 2) return false;
    for (int i = 2; i * i <= n; i++)
        if (n % i == 0) return false;
    return true;
}
