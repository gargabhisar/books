// Chapter 14: Delegates, Events, and Lambdas
// Run: dotnet run --project ch14-delegates

var operations = new Dictionary<string, Func<int, int, int>>
{
    ["add"] = (a, b) => a + b,
    ["subtract"] = (a, b) => a - b,
    ["multiply"] = (a, b) => a * b,
};

foreach (string op in new[] { "add", "multiply" })
    Console.WriteLine($"10 {op} 3 = {operations[op](10, 3)}");

Console.WriteLine();

Predicate<int> isEven = n => n % 2 == 0;
var numbers = Enumerable.Range(1, 10).Where(n => isEven(n));
Console.WriteLine($"Evens 1-10: {string.Join(", ", numbers)}");

Console.WriteLine();

var button = new Button();
button.Clicked += () => Console.WriteLine("Button was clicked!");
button.Clicked += () => Console.WriteLine("Second handler fired.");
button.Click();

Console.WriteLine();

int factor = 3;
Func<int, int> scale = x => x * factor;
factor = 5;
Console.WriteLine($"Closure: scale(4) = {scale(4)} (factor is now {factor})");
