public class Employee
{
    public static int Count { get; private set; }

    public string Name { get; }
    public int Id { get; }

    public Employee(string name)
    {
        Name = name;
        Id = ++Count;
    }
}
