public class BankAccount
{
    private decimal _balance;

    public string Holder { get; }
    public decimal Balance => _balance;

    public BankAccount(string holder, decimal initial = 0)
    {
        Holder = holder;
        _balance = initial;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Deposit must be positive.", nameof(amount));
        _balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Withdrawal must be positive.", nameof(amount));
        if (amount > _balance)
            throw new InsufficientFundsException(amount, _balance);
        _balance -= amount;
    }
}
