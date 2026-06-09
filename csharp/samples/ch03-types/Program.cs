// Chapter 3: Types and Variables
// Run: dotnet run --project ch03-types

string productName = "Keyboard";
decimal price = 79.99m;
int quantity = 2;
decimal total = price * quantity;

Console.WriteLine($"Product: {productName}");
Console.WriteLine($"Price:   {price:C}");
Console.WriteLine($"Qty:     {quantity}");
Console.WriteLine($"Total:   {total:C}");

Console.WriteLine();

Console.Write("Enter a temperature in Celsius: ");
string? input = Console.ReadLine();

if (double.TryParse(input, out double celsius))
{
    double fahrenheit = celsius * 9 / 5 + 32;
    Console.WriteLine($"{celsius}°C = {fahrenheit:F1}°F");
}
else
{
    Console.WriteLine("Invalid number.");
}
