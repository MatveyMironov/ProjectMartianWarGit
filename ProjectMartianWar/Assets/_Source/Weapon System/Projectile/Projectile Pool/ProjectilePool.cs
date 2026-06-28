using System.Collections.Generic;
using UnityEngine;
using WeaponSystem.Projectile;

namespace WeaponSystem
{
    public class ProjectilePool : IProjectilePool
    {
        private readonly ProjectileMB _projectilePrefab;
        private readonly Transform _projectilesParent;

        private readonly int _increaseSize;

        public ProjectilePool(ProjectileMB projectilePrefab,
                              Transform projectilesParent,
                              int initialSize,
                              int increaseSize)
        {
            _projectilePrefab = projectilePrefab != null ? projectilePrefab : throw new System.ArgumentNullException(nameof(projectilePrefab));
            _projectilesParent = projectilesParent != null ? projectilesParent : throw new System.ArgumentNullException(nameof(projectilesParent));
            _increaseSize = increaseSize;

            IncreasePool(initialSize);
        }

        private readonly Queue<ProjectileMB> _availableProjectiles = new();

        public ProjectileMB GetProjectile()
        {
            if (!_availableProjectiles.TryDequeue(out ProjectileMB projectile))
            {
                IncreasePool(_increaseSize);
                projectile = _availableProjectiles.Dequeue();
            }

            projectile.OnDeath += ReleaseThisProjectile;
            return projectile;

            void ReleaseThisProjectile()
            {
                projectile.OnDeath -= ReleaseThisProjectile;
                ReleaseProjectile(projectile);
            }
        }

        public void ReleaseProjectile(ProjectileMB projectile)
        {
            _availableProjectiles.Enqueue(projectile);
        }

        private void IncreasePool(int size)
        {
            for (int i = 0; i < size; i++)
            {
                ProjectileMB projectile = Object.Instantiate(_projectilePrefab, _projectilesParent);
                _availableProjectiles.Enqueue(projectile);
            }
        }
    }
}