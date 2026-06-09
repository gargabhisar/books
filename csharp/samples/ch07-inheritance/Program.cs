// Chapter 7: Inheritance and Polymorphism
// Run: dotnet run --project ch07-inheritance

Console.WriteLine("=== Animals (polymorphism) ===");

Animal[] animals =
[
    new Dog { Name = "Rex" },
    new Cat { Name = "Luna" },
    new Animal { Name = "Generic" }
];

foreach (Animal animal in animals)
    animal.Speak();

Console.WriteLine();

Console.WriteLine("=== Shapes (virtual / override) ===");

Shape[] shapes =
[
    new Circle(3),
    new Rectangle(4, 6),
    new Circle(1.5)
];

double totalArea = 0;
int circleCount = 0;

foreach (Shape shape in shapes)
{
    Console.WriteLine(shape.Describe());
    totalArea += shape.Area();

    if (shape is Circle c)
        circleCount++;
}

Console.WriteLine();
Console.WriteLine($"Total area:  {totalArea:F2}");
Console.WriteLine($"Circle count: {circleCount}");

Console.WriteLine();

Console.WriteLine("=== PrintArea accepts any Shape ===");
PrintArea(new Circle(5));
PrintArea(new Rectangle(3, 4));

static void PrintArea(Shape shape) =>
    Console.WriteLine($"{shape.Name}: {shape.Area():F2}");
