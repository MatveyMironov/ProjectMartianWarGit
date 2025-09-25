using ProjectileSystem.ProjectilePool;
using System;
using UnityEngine;
using WeaponSystem.Shooter;

public class SingleProjectileShooter : IShooter
{
    private readonly ProjectilePool_MB _projectilePool;

    public SingleProjectileShooter(ProjectilePool_MB projectilePool)
    {
        _projectilePool = projectilePool != null ? projectilePool : throw new ArgumentNullException(nameof(projectilePool));
    }

    public void Shoot(Vector3 muzzlePosition, Quaternion muzzleRotation)
    {
        if (_projectilePool.TryGetObject(out var projectile))
        {
            projectile.transform.SetPositionAndRotation(muzzlePosition, muzzleRotation);
            projectile.gameObject.SetActive(true);
        }
    }
}
