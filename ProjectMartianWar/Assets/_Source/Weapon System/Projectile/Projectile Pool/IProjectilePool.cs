using WeaponSystem.Projectile;

namespace WeaponSystem
{
    public interface IProjectilePool
    {
        bool TryGetObject(out ProjectileMB projectile);
    }
}