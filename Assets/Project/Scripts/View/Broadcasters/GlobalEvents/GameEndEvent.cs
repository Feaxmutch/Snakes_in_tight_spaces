using Model;
using UnityEngine;

public class GameEndEvent : GlobalEvent
{
    [SerializeField] private GameStartEvent _startEvent;

    private void Awake()
    {
        _startEvent.Invoked += OnLevelStarted;
    }

    protected virtual void OnLevelStarted()
    {
        Level.CurrentLevel.Gamemode.Ended += OnInvoke;
    }
}
