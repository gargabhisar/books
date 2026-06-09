// Chapter 5: Methods and Parameters
// Run: dotnet run --project ch05-methods

PrintStats("Exam scores", 85, 92, 78, 95, 88);

Console.WriteLine();

if (TryDivide(17, 5, out int quotient))
    Console.WriteLine($"17 / 5 = {quotient}");

if (!TryDivide(10, 0, out _))
    Console.WriteLine("Cannot divide by zero.");

Console.WriteLine();

Greet("Alice");
Greet("Bob", greeting: "Good morning");

Console.WriteLine();

Console.WriteLine($"Is 17 prime? {IsPrime(17)}");
Console.WriteLine($"Is 18 prime? {IsPrime(18)}");

static void PrintStats(string label, params int[] values)
{
    Console.WriteLine($"--- {label} ---");
    Console.WriteLine($"Count:   {values.Length}");
    Console.WriteLine($"Sum:     {Sum(values)}");
    Console.WriteLine($"Average: {Average(values):F1}");
    Console.WriteLine($"Min:     {Min(values)}");
    Console.WriteLine($"Max:     {Max(values)}");
}

static int Sum(int[] numbers)
{
    int total = 0;
    foreach (int n in numbers)
        total += n;
    return total;
}

static double Average(int[] numbers) => (double)Sum(numbers) / numbers.Length;

static int Min(int[] numbers)
{
    int min = numbers[0];
    foreach (int n in numbers)
        if (n < min) min = n;
    return min;
}

static int Max(int[] numbers)
{
    int max = numbers[0];
    foreach (int n in numbers)
        if (n > max) max = n;
    return max;
}

static bool TryDivide(int a, int b, out int result)
{
    if (b == 0)
    {
        result = 0;
        return false;
    }

    result = a / b;
    return true;
}

static void Greet(string name, string greeting = "Hello")
{
    Console.WriteLine($"{greeting}, {name}!");
}

static bool IsPrime(int n)
{
    if (n < 2) return false;

    for (int i = 2; i * i <= n; i++)
        if (n % i == 0) return false;

    return true;
}
