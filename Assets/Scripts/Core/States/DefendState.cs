using UnityEngine;

public class DefendState : IGameState
{
    public GameState Id => GameState.Defend;

    public void Enter()
    {
        Time.timeScale = 1f;
    }

    public void Tick()
    {
    }

    public void Exit()
    {
    }
}
