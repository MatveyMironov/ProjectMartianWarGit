using UnityEngine;

namespace WeaponSystem.Shooter.ShooterFactory.Implementations
{
    [CreateAssetMenu(fileName = "New Single Projectile Shooter SO", menuName = "Weapon System/Shooter/Single Projectile Shooter")]
    internal class SingleProjectileShooterFactory_SO : AShooterFactory_SO
    {
        [SerializeField] private GameObject projectilePrefab;

        public override IShooter CreateShooter()
        {
            return new SingleProjectileShooter(projectilePrefab);
        }
    }
}