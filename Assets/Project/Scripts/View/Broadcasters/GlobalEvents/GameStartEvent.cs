using ViewModel;
using Model;

public class GameStartEvent : GlobalEvent
{
    private void OnEnable()
    {
        Level.Started += OnInvoke;
    }

    private void OnDisable()
    {
        Level.Started -= OnInvoke;
    }
}