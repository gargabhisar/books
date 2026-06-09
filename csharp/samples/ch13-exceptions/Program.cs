// Chapter 13: Exception Handling
// Run: dotnet run --project ch13-exceptions

Console.WriteLine($"SafeParse('42') = {SafeParseInt("42", 0)}");
Console.WriteLine($"SafeParse('abc') = {SafeParseInt("abc", -1)}");

Console.WriteLine();

var account = new BankAccount("Alice", 100m);
try
{
    account.Deposit(50m);
    Console.WriteLine($"Balance after deposit: {account.Balance:C}");
    account.Withdraw(200m);
}
catch (InsufficientFundsException ex)
{
    Console.WriteLine($"Caught: {ex.Message}");
}

Console.WriteLine();

Console.WriteLine("=== File read with catch ===");
try
{
    string content = File.ReadAllText("nonexistent-file.txt");
    Console.WriteLine(content);
}
catch (FileNotFoundException)
{
    Console.WriteLine("File not found — returning empty.");
}

static int SafeParseInt(string input, int defaultValue) =>
    int.TryParse(input, out int result) ? result : defaultValue;
