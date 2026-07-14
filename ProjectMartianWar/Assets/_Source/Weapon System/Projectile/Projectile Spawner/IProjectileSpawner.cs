using WeaponSystem.Projectile;

namespace WeaponSystem
{
    public interface IProjectileSpawner
    {
        bool TrySpawnProjectile(out ProjectileMB projectile);
    }
}