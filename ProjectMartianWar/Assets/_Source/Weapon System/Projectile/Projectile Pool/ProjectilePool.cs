using ObjectPoolSystem;
using UnityEngine;
using WeaponSystem.Projectile;

namespace WeaponSystem
{
    public class ProjectilePool : AGenericPool<ProjectileMB>, IProjectilePool
    {
        private readonly ProjectileMB _projectilePrefab;
        private readonly Transform _projectilesRoot;

        public ProjectilePool(ProjectileMB projectilePrefab,
                              Transform projectilesParent,
                              int initialSize,
                              int extensionSize,
                              int maxSize) : base(initialSize, extensionSize, maxSize)
        {
            _projectilePrefab = projectilePrefab != null ? projectilePrefab : throw new System.ArgumentNullException(nameof(projectilePrefab));
            _projectilesRoot = projectilesParent != null ? projectilesParent : throw new System.ArgumentNullException(nameof(projectilesParent));

            Initialize();
        }

        protected override ProjectileMB CreateObject()
        {
            return Object.Instantiate(_projectilePrefab, _projectilesRoot);
        }
    }
}