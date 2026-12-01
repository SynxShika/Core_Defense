using UnityEngine;

public class CannonTurret : Turret
{
    [SerializeField] private CannonShell shellPrefab;

    protected override void Fire()
    {
        Pooling.Spawn(shellPrefab, firePoint.position, head.rotation);
    }
}
