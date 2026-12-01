public interface IGameState
{
    GameState Id { get; }
    void Enter();
    void Tick();
    void Exit();
}
