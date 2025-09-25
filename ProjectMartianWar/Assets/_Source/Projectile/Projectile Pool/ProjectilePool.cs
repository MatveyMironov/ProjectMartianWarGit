using ObjectPoolSystem;
using UnityEngine;

namespace ProjectileSystem.ProjectilePool
{
    public class ProjectilePool : GenericPool<Projectile_MB>
    {
        private readonly Transform _projectilesRoot;
        private readonly Projectile_MB _projectilePrefab;

        public ProjectilePool(int startPoolSize,
                              int defaultPoolSize,
                              int maxPoolSize,
                              Projectile_MB projectilePrefab,
                              Transform projectilesRoot) : base(startPoolSize,
                                                                defaultPoolSize,
                                                                maxPoolSize)
        {
            _projectilePrefab = projectilePrefab != null ? projectilePrefab : throw new System.ArgumentNullException(nameof(projectilePrefab));
            _projectilesRoot = projectilesRoot != null ? projectilesRoot : throw new System.ArgumentNullException(nameof(projectilesRoot));

            CreatePool();
        }

        protected override Projectile_MB CreateObject()
        {
            Projectile_MB projectile = Object.Instantiate(_projectilePrefab, _projectilesRoot);
            projectile.gameObject.SetActive(false);
            return projectile;
        }
    }
}