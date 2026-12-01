using UnityEngine;

public class BulletStressSpawner : MonoBehaviour
{
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private bool usePool = true;
    [SerializeField] private int bulletsPerFrame = 2;

    private void Awake()
    {
        Pooling.Enabled = usePool;
    }

    private void Update()
    {
        for (int i = 0; i < bulletsPerFrame; i++)
        {
            Quaternion rotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
            Pooling.Spawn(bulletPrefab, transform.position, rotation);
        }
    }
}
