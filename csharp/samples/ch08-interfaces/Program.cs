// Chapter 8: Interfaces and Abstract Classes
// Run: dotnet run --project ch08-interfaces

Console.WriteLine("=== Abstract shapes ===");
Shape[] shapes = [new Circle(3), new Rectangle(4, 6)];
foreach (Shape shape in shapes)
    Console.WriteLine(shape.Describe());

Console.WriteLine();

Console.WriteLine("=== Payment processors (interface) ===");
IPaymentProcessor[] processors = [new CreditCardProcessor(), new PayPalProcessor()];
foreach (var processor in processors)
    Checkout(processor, 150m);

Console.WriteLine();

Console.WriteLine("=== Generic repository ===");
var repo = new InMemoryRepository<Product>();
repo.Add(new Product(1, "Keyboard", 79.99m));
repo.Add(new Product(2, "Mouse", 29.99m));
foreach (var p in repo.GetAll())
    Console.WriteLine($"#{p.Id} {p.Name} — {p.Price:C}");

static void Checkout(IPaymentProcessor processor, decimal total)
{
    bool ok = processor.ProcessPayment(total);
    Console.WriteLine($"{processor.Name}: {(ok ? $"Paid {total:C}" : "Failed")}");
}
