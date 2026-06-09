// Chapter 16: Records, Tuples, and Pattern Matching
// Run: dotnet run --project ch16-records

var alice = new Person("Alice", 30);
var older = alice with { Age = 31 };
Console.WriteLine($"{alice} → {older}");
Console.WriteLine($"Equal? {alice == older}");

Console.WriteLine();

var (name, score) = GetTopStudent();
Console.WriteLine($"Top student: {name} scored {score}");

Console.WriteLine();

Address home = new("123 Main St", "Springfield", "12345");
Address updated = home with { City = "Shelbyville" };
Console.WriteLine($"{home.City} → {updated.City}");

Console.WriteLine();

object[] items = [42, "hello", new Person("Bob", 25), 3.14];
foreach (object item in items)
    Console.WriteLine($"  {Describe(item)}");

Console.WriteLine();

int[] numbers = [1, 2, 3, 4, 5];
Console.WriteLine($"Array pattern: {Summarize(numbers)}");
Console.WriteLine($"Array pattern: {Summarize([])}");
Console.WriteLine($"Array pattern: {Summarize([99])}");

static (string Name, int Score) GetTopStudent() => ("Alice", 95);

static string Describe(object obj) => obj switch
{
    int n => $"Integer: {n}",
    string s => $"String: {s}",
    Person p => $"Person: {p.Name}, age {p.Age}",
    double d => $"Double: {d:F2}",
    _ => "Unknown"
};

static string Summarize(int[] numbers) => numbers switch
{
    [] => "empty",
    [var single] => $"one element: {single}",
    [var first, var second, ..] => $"starts with {first}, {second}, plus {numbers.Length - 2} more"
};
