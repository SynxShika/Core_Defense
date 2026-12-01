using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.SceneManagement;

public static class Pooling
{
    private const int DefaultCapacity = 50;
    private const int MaxSize = 300;

    private static readonly Dictionary<GameObject, ObjectPool<GameObject>> Pools =
        new Dictionary<GameObject, ObjectPool<GameObject>>();

    private static Transform _root;

    public static bool Enabled { get; set; } = true;

    private static Transform Root
    {
        get
        {
            if (_root == null) _root = new GameObject("Pools").transform;
            return _root;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Initialize()
    {
        Pools.Clear();
        _root = null;
        Enabled = true;
        SceneManager.sceneUnloaded -= HandleSceneUnloaded;
        SceneManager.sceneUnloaded += HandleSceneUnloaded;
    }

    private static void HandleSceneUnloaded(Scene scene)
    {
        Pools.Clear();
        _root = null;
    }

    public static T Spawn<T>(T prefab, Vector3 position, Quaternion rotation) where T : Component
    {
        T instance;

        if (Enabled)
        {
            GameObject go = GetPool(prefab.gameObject).Get();
            go.transform.SetPositionAndRotation(position, rotation);
            go.SetActive(true);
            instance = go.GetComponent<T>();
        }
        else
        {
            instance = Object.Instantiate(prefab, position, rotation);
        }

        if (instance.TryGetComponent(out IPoolable poolable)) poolable.OnSpawned();
        return instance;
    }

    public static void Despawn(GameObject go)
    {
        if (go.TryGetComponent(out PooledObject pooled)) pooled.ReturnToPool();
        else Object.Destroy(go);
    }

    private static ObjectPool<GameObject> GetPool(GameObject prefab)
    {
        if (Pools.TryGetValue(prefab, out ObjectPool<GameObject> existing)) return existing;

        ObjectPool<GameObject> pool = null;
        pool = new ObjectPool<GameObject>(
            () => CreateInstance(prefab, pool),
            null,
            go => go.SetActive(false),
            go => Object.Destroy(go),
            true,
            DefaultCapacity,
            MaxSize);

        Pools[prefab] = pool;
        return pool;
    }

    private static GameObject CreateInstance(GameObject prefab, ObjectPool<GameObject> pool)
    {
        GameObject go = Object.Instantiate(prefab, Root);
        go.SetActive(false);

        PooledObject pooled = go.GetComponent<PooledObject>();
        if (pooled == null) pooled = go.AddComponent<PooledObject>();
        pooled.Pool = pool;

        return go;
    }
}
