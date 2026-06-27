using WeaponSystem.Projectile;

namespace WeaponSystem
{
    public class PoolProjectileSpawner : IProjectileSpawner
    {
        private readonly IProjectilePool _pool;

        public PoolProjectileSpawner(IProjectilePool pool)
        {
            _pool = pool ?? throw new System.ArgumentNullException(nameof(pool));
        }

        public ProjectileMB SpawnProjectile()
        {
            return _pool.GetProjectile();
        }
    }
}