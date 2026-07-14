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

        public bool TrySpawnProjectile(out ProjectileMB projectile)
        {
            return _pool.TryGetObject(out projectile);
        }
    }
}