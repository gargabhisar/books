public readonly struct Temperature
{
    public double Celsius { get; }

    public Temperature(double celsius) => Celsius = celsius;

    public double ToFahrenheit() => Celsius * 9 / 5 + 32;

    public override string ToString() => $"{Celsius}°C";
}
