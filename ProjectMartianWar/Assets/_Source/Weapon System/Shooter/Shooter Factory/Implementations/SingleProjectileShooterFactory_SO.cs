using ProjectileSystem;
using ProjectileSystem.ProjectilePool;
using UnityEngine;

namespace WeaponSystem.Shooter.ShooterFactory.Implementations
{
    [CreateAssetMenu(fileName = "New Single Projectile Shooter SO", menuName = "Weapon System/Shooter/Single Projectile Shooter")]
    internal class SingleProjectileShooterFactory_SO : AShooterFactory_SO
    {
        [SerializeField] private Projectile_MB.ProjectileConfiguration projectileConfiguration;

        public override IShooter CreateShooter(ProjectilePool_MB projectilePool)
        {
            return new SingleProjectileShooter(projectilePool, projectileConfiguration);
        }
    }
}