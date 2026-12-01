using UnityEngine;
using UnityEngine.Pool;

public class PooledObject : MonoBehaviour
{
    public ObjectPool<GameObject> Pool { get; set; }

    public void ReturnToPool()
    {
        if (Pool == null || !gameObject.activeSelf) return;
        Pool.Release(gameObject);
    }
}
