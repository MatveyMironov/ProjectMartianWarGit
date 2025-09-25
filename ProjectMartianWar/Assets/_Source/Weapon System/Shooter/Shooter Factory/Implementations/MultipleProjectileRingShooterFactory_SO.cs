using ProjectileSystem;
using ProjectileSystem.ProjectilePool;
using UnityEngine;
using WeaponSystem.Shooter.Implementations;

namespace WeaponSystem.Shooter.ShooterFactory.Implementations
{
    [CreateAssetMenu(fileName = "New Multiple Projectile Ring Shooter SO", menuName = "Weapon System/Shooter/Multiple Projectile Ring Shooter")]
    internal class MultipleProjectileRingShooterFactory_SO : AShooterFactory_SO
    {
        [SerializeField] private Projectile_MB.ProjectileConfiguration projectileConfiguration;
        [SerializeField] private MultipleProjectileRingShooter.RingConfiguration ringConfiguration;

        public override IShooter CreateShooter(ProjectilePool_MB projectilePool)
        {
            return new MultipleProjectileRingShooter(projectilePool, projectileConfiguration, ringConfiguration);
        }
    }
}
