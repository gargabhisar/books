// Chapter 9: Encapsulation and Properties
// Run: dotnet run --project ch09-encapsulation

var email = new EmailAddress("Alice@Example.COM");
Console.WriteLine($"Email: {email}");

var counter = new Counter();
counter.Increment();
counter.Increment();
Console.WriteLine($"Counter: {counter.Value}");

var temp = new Temperature { Celsius = 25 };
Console.WriteLine($"{temp.Celsius}°C = {temp.Fahrenheit:F1}°F");
temp.Fahrenheit = 32;
Console.WriteLine($"After setting 32°F: {temp.Celsius:F1}°C");

var product = new Product { Name = "Monitor", Sku = "MON-27", Price = 299.99m };
Console.WriteLine($"{product.Name} ({product.Sku}): {product.Price:C}");

var days = new WeekDays();
Console.WriteLine($"Midweek: {days[2]}, Weekend: {days[5]}");
