using System;

public static class GameEvents
{
    public static event Action<Enemy> EnemyKilled;
    public static event Action<int> WaveCleared;
    public static event Action TurretPlaced;

    public static void RaiseEnemyKilled(Enemy enemy)
    {
        EnemyKilled?.Invoke(enemy);
    }

    public static void RaiseWaveCleared(int wave)
    {
        WaveCleared?.Invoke(wave);
    }

    public static void RaiseTurretPlaced()
    {
        TurretPlaced?.Invoke();
    }
}
