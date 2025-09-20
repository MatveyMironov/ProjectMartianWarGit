using System;
using UnityEngine;
using WeaponSystem.Shooter;

public class SingleProjectileShooter : IShooter
{
    private readonly GameObject _projectilePrefab;

    public SingleProjectileShooter(GameObject projectilePrefab)
    {
        _projectilePrefab = projectilePrefab != null ? projectilePrefab : throw new ArgumentNullException(nameof(projectilePrefab));
    }

    public void Shoot(Vector3 muzzlePosition, Quaternion muzzleRotation)
    {
        UnityEngine.Object.Instantiate(_projectilePrefab, muzzlePosition, muzzleRotation);
    }
}
