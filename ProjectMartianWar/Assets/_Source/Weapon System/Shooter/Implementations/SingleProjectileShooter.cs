using ProjectileSystem;
using ProjectileSystem.ProjectilePool;
using System;
using UnityEngine;
using WeaponSystem.Shooter;

public class SingleProjectileShooter : IShooter
{
    private readonly ProjectilePool_MB _projectilePool;
    private readonly Projectile_MB.ProjectileData _projectileData;

    public SingleProjectileShooter(ProjectilePool_MB projectilePool, Projectile_MB.ProjectileData projectileData)
    {
        _projectilePool = projectilePool != null ? projectilePool : throw new ArgumentNullException(nameof(projectilePool));
        _projectileData = projectileData;
    }

    public void Shoot(Vector3 muzzlePosition, Quaternion muzzleRotation)
    {
        if (_projectilePool.TryGetObject(out var projectile))
        {
            projectile.transform.SetPositionAndRotation(muzzlePosition, muzzleRotation);
            projectile.Setup(_projectileData);
        }
    }
}
