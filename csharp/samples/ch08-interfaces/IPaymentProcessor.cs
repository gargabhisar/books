public interface IPaymentProcessor
{
    string Name { get; }
    bool ProcessPayment(decimal amount);
}

public class CreditCardProcessor : IPaymentProcessor
{
    public string Name => "Credit Card";
    public bool ProcessPayment(decimal amount) =>
        amount > 0 && amount <= 10_000;
}

public class PayPalProcessor : IPaymentProcessor
{
    public string Name => "PayPal";
    public bool ProcessPayment(decimal amount) => amount > 0;
}
