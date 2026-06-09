public class EmailAddress
{
    private string _value = "";

    public string Value
    {
        get => _value;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || !value.Contains('@'))
                throw new ArgumentException("Invalid email address.", nameof(value));
            _value = value.Trim().ToLowerInvariant();
        }
    }

    public EmailAddress(string value) => Value = value;

    public override string ToString() => _value;
}
