public class BankAccount
{
    private decimal _balance;

    public string AccountHolder { get; }
    public decimal Balance => _balance;

    public BankAccount(string accountHolder, decimal initialDeposit = 0)
    {
        AccountHolder = accountHolder;
        if (initialDeposit < 0)
            throw new ArgumentException("Initial deposit cannot be negative.");
        _balance = initialDeposit;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Deposit must be positive.");
        _balance += amount;
    }

    public bool Withdraw(decimal amount)
    {
        if (amount <= 0 || amount > _balance)
            return false;
        _balance -= amount;
        return true;
    }

    public override string ToString() =>
        $"{AccountHolder}: {Balance:C}";
}
