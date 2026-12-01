using UnityEngine;

public class EndState : IGameState
{
    public EndState(GameState id)
    {
        Id = id;
    }

    public GameState Id { get; }

    public void Enter()
    {
        Time.timeScale = 0f;
    }

    public void Tick()
    {
    }

    public void Exit()
    {
    }
}
