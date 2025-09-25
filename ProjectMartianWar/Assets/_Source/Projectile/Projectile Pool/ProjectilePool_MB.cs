using UnityEngine;

namespace ProjectileSystem.ProjectilePool
{
    public class ProjectilePool_MB : MonoBehaviour, IProjectilePoolGetObject
    {
        [SerializeField] private int startPoolSize;
        [SerializeField] private int defaultPoolExpand;
        [SerializeField] private int maxPoolSize;
        [SerializeField] private AProjectile_MB projectilePrefab;
        [SerializeField] private Transform projectilesRoot;

        private ProjectilePool _projectilePool;
        public ProjectilePool ProjectilePool
        {
            get
            {
                _projectilePool ??= new(startPoolSize, defaultPoolExpand, maxPoolSize, projectilePrefab, projectilesRoot);
                return _projectilePool;
            }
        }

        public void ClearPool()
        {
            ProjectilePool.ClearPool();
        }

        public bool TryGetObject(out AProjectile_MB projectile)
        {
            return ProjectilePool.TryGetObject(out projectile);
        }
    }
}