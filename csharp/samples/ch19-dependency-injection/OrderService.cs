public class OrderService(IOrderRepository repository)
{
    public Order? GetOrder(int id) => repository.GetById(id);

    public decimal GetTotalRevenue() =>
        repository.GetAll().Sum(o => o.Total);

    public void CreateOrder(int id, string customer, decimal total) =>
        repository.Save(new Order(id, customer, total));
}
