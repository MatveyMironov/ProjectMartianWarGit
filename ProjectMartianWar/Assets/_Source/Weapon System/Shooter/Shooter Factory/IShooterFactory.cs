using ProjectileSystem.ProjectilePool;

namespace WeaponSystem.Shooter.ShooterFactory
{
    public interface IShooterFactory
    {
        public IShooter CreateShooter(ProjectilePool_MB projectilePool);
    }
}
