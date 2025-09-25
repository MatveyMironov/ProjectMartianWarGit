using ObjectPoolSystem;
using UnityEngine;

namespace ProjectileSystem.ProjectilePool
{
    public class ProjectilePool : GenericPool<AProjectile_MB>
    {
        private readonly Transform _projectilesRoot;
        private readonly AProjectile_MB _projectilePrefab;

        public ProjectilePool(int startPoolSize,
                              int defaultPoolSize,
                              int maxPoolSize,
                              AProjectile_MB projectilePrefab,
                              Transform projectilesRoot) : base(startPoolSize,
                                                                defaultPoolSize,
                                                                maxPoolSize)
        {
            _projectilePrefab = projectilePrefab != null ? projectilePrefab : throw new System.ArgumentNullException(nameof(projectilePrefab));
            _projectilesRoot = projectilesRoot != null ? projectilesRoot : throw new System.ArgumentNullException(nameof(projectilesRoot));

            CreatePool();
        }

        protected override AProjectile_MB CreateObject()
        {
            AProjectile_MB projectile = Object.Instantiate(_projectilePrefab, _projectilesRoot);
            projectile.gameObject.SetActive(false);
            return projectile;
        }
    }
}