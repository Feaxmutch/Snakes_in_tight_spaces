using Model;

public class GameCompleteEvent : GameEndEvent
{
    protected override void OnLevelStarted()
    {
        Level.CurrentLevel.Gamemode.Completed += OnInvoke;
    }
}
