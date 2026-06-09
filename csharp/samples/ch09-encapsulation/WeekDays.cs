public class WeekDays
{
    private readonly string[] _days =
        ["Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun"];

    public string this[int index] => _days[index];
}
