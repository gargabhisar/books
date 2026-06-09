public class Animal
{
    public string Name { get; set; } = "Unknown";

    public virtual void Speak() =>
        Console.WriteLine($"{Name} makes a sound.");
}

public class Dog : Animal
{
    public override void Speak() =>
        Console.WriteLine($"{Name} says: Woof!");
}

public class Cat : Animal
{
    public override void Speak()
    {
        base.Speak();
        Console.WriteLine($"{Name} purrs.");
    }
}
