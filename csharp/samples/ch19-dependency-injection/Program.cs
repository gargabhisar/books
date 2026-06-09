// Chapter 19: Dependency Injection
// Run: dotnet run --project ch19-dependency-injection

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();
builder.Services.AddScoped<OrderService>();

using var host = builder.Build();

using (var scope = host.Services.CreateScope())
{
    var service = scope.ServiceProvider.GetRequiredService<OrderService>();

    var order = service.GetOrder(1);
    Console.WriteLine($"Order #1: {order?.Customer} — {order?.Total:C}");
    Console.WriteLine($"Total revenue: {service.GetTotalRevenue():C}");

    service.CreateOrder(3, "Carol", 175m);
    Console.WriteLine($"After new order: {service.GetTotalRevenue():C}");
}

// Scoped services are resolved per scope; singleton repo is shared.
using (var scope2 = host.Services.CreateScope())
{
    var service2 = scope2.ServiceProvider.GetRequiredService<OrderService>();
    Console.WriteLine($"Orders visible in new scope: {service2.GetTotalRevenue():C}");
}
