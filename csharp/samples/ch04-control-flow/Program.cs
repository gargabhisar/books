// Chapter 4: Control Flow
// Run: dotnet run --project ch04-control-flow

Console.WriteLine("=== FizzBuzz (1-20) ===");
for (int i = 1; i <= 20; i++)
{
    string output = (i % 3 == 0, i % 5 == 0) switch
    {
        (true, true) => "FizzBuzz",
        (true, false) => "Fizz",
        (false, true) => "Buzz",
        _ => i.ToString()
    };

    Console.WriteLine(output);
}

Console.WriteLine();

string[] fruits = ["apple", "banana", "cherry", "date"];
string longest = "";

foreach (string fruit in fruits)
{
    if (fruit.Length > longest.Length)
        longest = fruit;
}

Console.WriteLine($"Longest fruit: {longest}");

Console.WriteLine();

Console.WriteLine("Enter numbers (0 to finish):");
int sum = 0;
int count = 0;

while (true)
{
    Console.Write("> ");
    if (!int.TryParse(Console.ReadLine(), out int number))
    {
        Console.WriteLine("Please enter a valid integer.");
        continue;
    }

    if (number == 0) break;

    sum += number;
    count++;
}

if (count > 0)
{
    Console.WriteLine($"Sum:     {sum}");
    Console.WriteLine($"Average: {(double)sum / count:F2}");
}
else
{
    Console.WriteLine("No numbers entered.");
}
