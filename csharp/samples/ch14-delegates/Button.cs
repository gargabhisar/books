public class Button
{
    public event Action? Clicked;

    public void Click() => Clicked?.Invoke();
}
