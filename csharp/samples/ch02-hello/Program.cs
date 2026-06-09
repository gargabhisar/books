// Chapter 2: Getting Started
// Run: dotnet run --project ch02-hello

Console.Write("What is your name? ");
string name = Console.ReadLine() ?? "stranger";

Console.WriteLine(Greeter.Greet(name));
