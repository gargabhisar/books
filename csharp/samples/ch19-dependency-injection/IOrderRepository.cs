public record Order(int Id, string Customer, decimal Total);

public interface IOrderRepository
{
    Order? GetById(int id);
    IReadOnlyList<Order> GetAll();
    void Save(Order order);
}

public class InMemoryOrderRepository : IOrderRepository
{
    private readonly Dictionary<int, Order> _orders = new()
    {
        [1] = new Order(1, "Alice", 100m),
        [2] = new Order(2, "Bob", 250m),
    };

    public Order? GetById(int id) => _orders.GetValueOrDefault(id);
    public IReadOnlyList<Order> GetAll() => _orders.Values.ToList();
    public void Save(Order order) => _orders[order.Id] = order;
}
