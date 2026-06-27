using WeaponSystem.Projectile;

namespace WeaponSystem
{
    public interface IProjectilePool
    {
        ProjectileMB GetProjectile();
        void ReleaseProjectile(ProjectileMB projectile);
    }
}