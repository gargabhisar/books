public class Shape
{
    public virtual string Name => GetType().Name;

    public virtual double Area() => 0;

    public virtual string Describe() => $"{Name}, area = {Area():F2}";
}
