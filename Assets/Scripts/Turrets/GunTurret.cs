using UnityEngine;

public class GunTurret : Turret
{
    [SerializeField] private Bullet bulletPrefab;

    protected override void Fire()
    {
        Pooling.Spawn(bulletPrefab, firePoint.position, head.rotation);
    }
}
