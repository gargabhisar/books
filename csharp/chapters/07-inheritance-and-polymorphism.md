# Chapter 7: Inheritance and Polymorphism

Chapter 6 introduced classes as blueprints for objects. **Inheritance** lets you define a new class based on an existing one, reusing and extending its behavior. **Polymorphism** lets you treat different derived types through a common base reference.

Together, these are the foundation of object-oriented design in C#.

## What is inheritance?

**Inheritance** creates an **is-a** relationship. A `Dog` is an `Animal`. A `Circle` is a `Shape`.

The derived class (child) inherits members from the base class (parent) and can add or replace behavior:

```csharp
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
```

Syntax: `class Derived : Base`

A class can inherit from **one** base class only. C# does not support multiple inheritance of classes (interfaces fill that role in Chapter 8).

## Accessing base class members

Use the `base` keyword to call the parent implementation:

```csharp
public class Cat : Animal
{
    public override void Speak()
    {
        base.Speak();   // call Animal.Speak first
        Console.WriteLine($"{Name} also purrs.");
    }
}
```

Use `base(...)` in constructors to chain to the parent constructor:

```csharp
public class Employee
{
    public string Name { get; }
    public Employee(string name) => Name = name;
}

public class Manager : Employee
{
    public string Department { get; }

    public Manager(string name, string department) : base(name)
    {
        Department = department;
    }
}
```

## Constructors and inheritance

When you create a derived object, base class constructors run first — from the root base down to the derived class.

```csharp
public class A
{
    public A() => Console.WriteLine("A");
}

public class B : A
{
    public B() => Console.WriteLine("B");
}

new B();   // prints "A" then "B"
```

If the base class has no parameterless constructor, the derived class must call a base constructor explicitly with `: base(...)`.

## virtual, override, and new

### virtual and override

By default, methods are **not** polymorphic. If a derived class defines a method with the same name as the base, it **hides** the base method unless you use `virtual` / `override`:

```csharp
public class Shape
{
    public virtual double Area() => 0;
    public virtual string Describe() => $"Shape (area {Area():F2})";
}

public class Circle : Shape
{
    public double Radius { get; }

    public Circle(double radius) => Radius = radius;

    public override double Area() => Math.PI * Radius * Radius;
    public override string Describe() => $"Circle r={Radius} (area {Area():F2})";
}
```

| Keyword | Where | Purpose |
|---------|-------|---------|
| `virtual` | Base method | Allows overriding in derived classes |
| `override` | Derived method | Replaces the base implementation |

When you call through a base reference, the **runtime type** determines which override runs:

```csharp
Shape shape = new Circle(5);
Console.WriteLine(shape.Area());   // 78.54 — Circle.Area, not Shape.Area
```

This is **polymorphism** — one interface (base type), many implementations (derived types).

### The `new` keyword

If a base method is not `virtual`, a derived class can **hide** it with `new`:

```csharp
public class Parent
{
    public void Greet() => Console.WriteLine("Hello from Parent");
}

public class Child : Parent
{
    public new void Greet() => Console.WriteLine("Hello from Child");
}

var child = new Child();
child.Greet();              // Hello from Child

Parent p = child;
p.Greet();                  // Hello from Parent — no polymorphism
```

`new` breaks polymorphism. Prefer `virtual`/`override` when you want derived behavior through a base reference.

## Polymorphism in practice

Store different derived types in a collection of base references:

```csharp
Shape[] shapes =
[
    new Circle(3),
    new Rectangle(4, 6),
    new Circle(1.5)
];

foreach (Shape shape in shapes)
{
    Console.WriteLine(shape.Describe());
}
```

Each iteration calls the correct `Describe()` for the actual object type. This is how UI frameworks draw different controls, how game engines update different entities, and how payment systems process different providers — all through a common base type or interface.

Runnable version: [`samples/ch07-inheritance`](../samples/ch07-inheritance/).

## sealed classes and methods

### sealed class

A **sealed class** cannot be inherited:

```csharp
public sealed class FinalVersion
{
    // No class can derive from FinalVersion
}
```

Use `sealed` when inheritance would be unsafe or misleading — for example, `string` is sealed.

### sealed method

A **sealed override** stops further overriding down the chain:

```csharp
public class A
{
    public virtual void M() { }
}

public class B : A
{
    public sealed override void M() { }
}

public class C : B
{
    // public override void M() { }   // Compile error — B.M is sealed
}
```

## Abstract classes (preview)

An **abstract class** cannot be instantiated and may contain abstract methods with no body:

```csharp
public abstract class Shape
{
    public abstract double Area();
}
```

You cannot write `new Shape()`. Concrete derived classes must implement `Area()`.

Abstract classes are a middle ground between a full base implementation and an interface. Chapter 8 covers them in depth, along with when to choose abstract class vs interface.

## Upcasting and downcasting

### Upcasting (implicit)

Assigning a derived reference to a base variable is always safe and implicit:

```csharp
Circle circle = new Circle(5);
Shape shape = circle;   // upcast — no syntax needed
```

You lose access to derived-only members through the base reference:

```csharp
shape.Area();     // OK
// shape.Radius;  // Compile error — Shape has no Radius
```

### Downcasting

Convert a base reference back to a derived type when you know the runtime type:

**With `is` and a declaration pattern:**

```csharp
if (shape is Circle c)
{
    Console.WriteLine($"Radius: {c.Radius}");
}
```

**With `as` (returns null if cast fails):**

```csharp
var rect = shape as Rectangle;
if (rect is not null)
    Console.WriteLine($"Width: {rect.Width}");
```

**Direct cast (throws if wrong type):**

```csharp
var circle = (Circle)shape;   // InvalidCastException if shape is not a Circle
```

Prefer `is` pattern matching over direct casts — it's safer and more readable.

## Composition vs inheritance

**Inheritance** models **is-a**: `Dog` is an `Animal`.

**Composition** models **has-a**: a `Car` has an `Engine`.

```csharp
public class Engine
{
    public void Start() => Console.WriteLine("Engine started");
}

public class Car
{
    private readonly Engine _engine = new();

    public void Start() => _engine.Start();
}
```

| Inheritance | Composition |
|-------------|-------------|
| Tight coupling to base class hierarchy | Looser coupling via contained objects |
| Harder to change base behavior | Easier to swap components |
| Good for true subtype relationships | Good for combining capabilities |

**Favor composition over inheritance** when:
- The relationship is has-a, not is-a
- You need behavior from multiple sources
- The base class would expose methods the derived class shouldn't have

Use inheritance when polymorphism and shared interface genuinely simplify the design.

## The Liskov Substitution Principle

The **Liskov Substitution Principle (LSP)** states: if `S` is a subtype of `T`, you should be able to use `S` anywhere `T` is expected without breaking correctness.

In C# terms: code that accepts a `Shape` should work correctly whether you pass a `Circle` or `Rectangle`.

Violations happen when a derived class changes expected behavior:

```csharp
// Bad: Square inherits Rectangle but breaks SetWidth independently
public class Square : Rectangle
{
    public override void SetWidth(double w) { base.SetWidth(w); base.SetHeight(w); }
}
```

If client code expects a `Rectangle` where width and height are independent, passing a `Square` breaks that assumption. This is a design smell — often a sign that composition or a shared interface is the better model.

Design derived classes so they honor the base class contract.

## protected members

Derived classes can access `protected` members of the base class:

```csharp
public class Account
{
    protected decimal Balance;
}

public class SavingsAccount : Account
{
    public void ApplyInterest(decimal rate) =>
        Balance += Balance * rate;   // OK — Balance is protected
}
```

`protected` sits between `private` (same class only) and `public` (everywhere). Use it for members that subclasses need but external callers should not touch directly.

## Putting it together: Shape hierarchy

```csharp
public class Shape
{
    public virtual string Name => GetType().Name;
    public virtual double Area() => 0;
    public virtual string Describe() => $"{Name}, area = {Area():F2}";
}

public class Rectangle : Shape
{
    public double Width { get; }
    public double Height { get; }

    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }

    public override double Area() => Width * Height;
}

public class Circle : Shape
{
    public double Radius { get; }
    public Circle(double radius) => Radius = radius;
    public override double Area() => Math.PI * Radius * Radius;
}
```

A method that accepts `Shape` works with any derived type:

```csharp
static void PrintArea(Shape shape) =>
    Console.WriteLine($"{shape.Name}: {shape.Area():F2}");

PrintArea(new Circle(5));        // Circle: 78.54
PrintArea(new Rectangle(3, 4));  // Rectangle: 12.00
```

## Common pitfalls

**Forgetting `virtual`.** Without `virtual` on the base method, `override` won't compile and polymorphism won't work.

**Overusing inheritance.** Not every shared code path needs a base class. A static helper or composition may be simpler.

**Deep hierarchies.** More than two or three levels of inheritance often signals a design problem. Prefer shallow trees and interfaces.

**Downcasting everywhere.** If you frequently cast base references to derived types, consider whether the base abstraction is missing a method, or whether separate interfaces would help.

## Key takeaways

- Inheritance creates an **is-a** relationship: `class Derived : Base`
- Use `virtual` / `override` for polymorphic method dispatch
- A base reference can point to a derived object; the runtime type picks the method
- `sealed` blocks further inheritance or overriding
- Upcast implicitly; downcast safely with `is` or `as`
- Prefer **composition** when the relationship is has-a
- Derived types must honor the **Liskov Substitution Principle**

## Exercises

1. Add a `Triangle` class to the shape hierarchy with base, height, and `Area() => 0.5 * base * height`.
2. Create `Vehicle` → `Car` and `Motorcycle` with overridden `StartEngine()` methods. Store them in a `Vehicle[]` and call `StartEngine()` in a loop.
3. Use `is` pattern matching to count how many shapes in an array are `Circle` instances.
4. Refactor exercise 2 using composition: `Car` has-a `Engine` instead of inheriting from `Vehicle`. When is each approach better?
5. Run [`samples/ch07-inheritance`](../samples/ch07-inheritance/) and add a `Triangle` class.

---

**Previous:** [Chapter 6: Classes and Objects](06-classes-and-objects.md) · **Next:** [Chapter 8: Interfaces and Abstract Classes](08-interfaces-and-abstract-classes.md)
