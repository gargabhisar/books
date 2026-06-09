# Chapter 19: Dependency Injection

Hard-coding dependencies makes code rigid and hard to test:

```csharp
// Tight coupling
public class OrderService
{
    private readonly SqlOrderRepository _repo = new();
}
```

**Dependency Injection (DI)** supplies dependencies from the outside. Classes depend on **abstractions** (interfaces), not concrete implementations.

## Constructor injection

The most common pattern:

```csharp
public interface IOrderRepository
{
    Order? GetById(int id);
    void Save(Order order);
}

public class OrderService
{
    private readonly IOrderRepository _repository;

    public OrderService(IOrderRepository repository)
    {
        _repository = repository;
    }

    public Order? GetOrder(int id) => _repository.GetById(id);
}
```

C# 12 primary constructor syntax:

```csharp
public class OrderService(IOrderRepository repository)
{
    public Order? GetOrder(int id) => repository.GetById(id);
}
```

The caller (or DI container) provides `IOrderRepository` at construction time.

## Microsoft.Extensions.DependencyInjection

ASP.NET Core and worker services use the built-in DI container:

```csharp
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();
builder.Services.AddScoped<OrderService>();

var host = builder.Build();
var service = host.Services.GetRequiredService<OrderService>();
```

## Service lifetimes

| Lifetime | Created | Use for |
|----------|---------|---------|
| **Singleton** | Once per application | Stateless services, caches, config |
| **Scoped** | Once per request/scope | DbContext, per-user state |
| **Transient** | Every time requested | Lightweight, stateless helpers |

```csharp
builder.Services.AddSingleton<ICacheService, MemoryCacheService>();
builder.Services.AddScoped<IOrderRepository, SqlOrderRepository>();
builder.Services.AddTransient<IEmailSender, SmtpEmailSender>();
```

### Captive dependency trap

Do not inject **Transient** into **Singleton** if the transient holds state — it becomes a accidental singleton. Inject **Scoped** into **Singleton** only through `IServiceScopeFactory`.

## Registering multiple implementations

```csharp
builder.Services.AddTransient<IPaymentProcessor, CreditCardProcessor>();
builder.Services.AddTransient<IPaymentProcessor, PayPalProcessor>();

// Inject all
public class CheckoutService(IEnumerable<IPaymentProcessor> processors) { }
```

## Testing with DI

Interfaces make unit testing straightforward:

```csharp
public class FakeRepository : IOrderRepository
{
    private readonly Dictionary<int, Order> _orders = new();

    public Order? GetById(int id) => _orders.GetValueOrDefault(id);
    public void Save(Order order) => _orders[order.Id] = order;
}

var service = new OrderService(new FakeRepository());
```

No database required for tests.

## DI in ASP.NET Core

Web apps register services in `Program.cs`:

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<IProductService, ProductService>();

var app = builder.Build();
app.MapControllers();
app.Run();
```

Controllers receive dependencies via constructor injection automatically.

## Key takeaways

- **DI** decouples classes from concrete implementations
- Depend on **interfaces**; inject via **constructors**
- **Singleton**, **Scoped**, and **Transient** control object lifetime
- `Microsoft.Extensions.DependencyInjection` is the standard container
- DI enables testability and flexible composition

> **Sample project:** [`samples/ch19-dependency-injection`](../samples/ch19-dependency-injection/)

## Exercises

1. Refactor a class that uses `new SqlConnection()` to accept `IDbConnection` via constructor.
2. Register `IEmailSender` as transient and `IConfiguration` as singleton in a console host.
3. Write a unit test for `OrderService` using a fake repository.
4. Explain why injecting `DbContext` as singleton is dangerous.

---

**Previous:** [Chapter 18: File I/O and Serialization](18-file-io-and-serialization.md) · **Next:** [Chapter 20: Building a Web API](20-building-a-web-api.md)
