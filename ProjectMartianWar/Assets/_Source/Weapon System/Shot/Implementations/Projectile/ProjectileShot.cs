using System;
using UnityEngine;
using WeaponSystem.Projectile;

namespace WeaponSystem.Shot.Implementations.Projectile
{
    public class ProjectileShot : IShot
    {
        private readonly IProjectileLauncher _projectileLauncher;

        public ProjectileShot(IProjectileLauncher projectileLauncher)
        {
            _projectileLauncher = projectileLauncher ?? throw new ArgumentNullException(nameof(projectileLauncher));
        }

        public void Shoot(Vector3 shotPosition, Vector3 shotDirection)
        {
            _projectileLauncher.TryLaunchProjectile(shotPosition, shotDirection, out _);
        }
    }
}