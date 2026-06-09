// Chapter 6: Classes and Objects
// Run: dotnet run --project ch06-classes

var book = new Book("The C# Player's Guide", "RB Whitaker", 400);
Console.WriteLine(book.Describe());

Console.WriteLine();

var account = new BankAccount("Alice", 500m);
account.Deposit(150m);
Console.WriteLine($"After deposit:  {account}");

bool withdrawn = account.Withdraw(200m);
Console.WriteLine($"Withdraw $200:  {withdrawn} — balance {account.Balance:C}");

withdrawn = account.Withdraw(1000m);
Console.WriteLine($"Withdraw $1000: {withdrawn} — balance {account.Balance:C}");

Console.WriteLine();

var cart = new ShoppingCart();
cart.Add("Keyboard");
cart.Add("Mouse");
cart.Add("Monitor");
cart.Print();
cart.Remove("Mouse");
Console.WriteLine();
cart.Print();

Console.WriteLine();

var temp = new Temperature(25);
Console.WriteLine($"{temp} = {temp.ToFahrenheit():F1}°F");

Console.WriteLine();

var e1 = new Employee("Alice");
var e2 = new Employee("Bob");
Console.WriteLine($"{e1.Name} (Id {e1.Id}), {e2.Name} (Id {e2.Id})");
Console.WriteLine($"Total employees created: {Employee.Count}");
