using UnityEngine;

public class WalkerSpawner : EnemySpawner
{
    [SerializeField] private Walker walkerPrefab;

    public override Enemy SpawnEnemy(Vector2 position)
    {
        return Pooling.Spawn(walkerPrefab, position, Quaternion.identity);
    }
}
