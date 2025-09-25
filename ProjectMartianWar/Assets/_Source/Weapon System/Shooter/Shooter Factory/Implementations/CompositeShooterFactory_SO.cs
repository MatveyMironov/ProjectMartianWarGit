using ProjectileSystem.ProjectilePool;
using UnityEngine;
using WeaponSystem.Shooter.Implementations;

namespace WeaponSystem.Shooter.ShooterFactory.Implementations
{
    [CreateAssetMenu(fileName = "New Composite Shooter SO", menuName = "Weapon System/Shooter/Composite Shooter")]
    internal class CompositeShooterFactory_SO : AShooterFactory_SO
    {
        [SerializeField] private AShooterFactory_SO[] shooterFactories = new AShooterFactory_SO[0];

        public override IShooter CreateShooter(ProjectilePool_MB projectilePool)
        {
            IShooter[] shooters = new IShooter[shooterFactories.Length];
            for (int i = 0; i < shooterFactories.Length; i++)
            {
                shooters[i] = shooterFactories[i].CreateShooter(projectilePool);
            }
            return new CompositeShooter(shooters);
        }
    }
}
