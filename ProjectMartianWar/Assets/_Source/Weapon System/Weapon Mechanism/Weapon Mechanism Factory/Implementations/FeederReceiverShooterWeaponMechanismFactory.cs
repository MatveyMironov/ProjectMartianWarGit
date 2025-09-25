using PositionProvider;
using ProjectileSystem.ProjectilePool;
using UnityEngine;
using WeaponSystem.Feeder;
using WeaponSystem.Feeder.FeederFactory;
using WeaponSystem.Receiver;
using WeaponSystem.Receiver.ReceiverFactory;
using WeaponSystem.Shooter;
using WeaponSystem.Shooter.ShooterFactory;
using WeaponSystem.WeaponMechanism.Implementations;

namespace WeaponSystem.WeaponMechanism.WeaponMechanismFactory.Implementations
{
    [CreateAssetMenu(fileName = "New Feeder Receiver Shooter Weapon Mechanism SO", menuName = "Weapon System/Weapon Mechanism/Feeder Receiver Shooter Weapon Mechanism")]
    public class FeederReceiverShooterWeaponMechanismFactory : AWeaponMechanismFactory_SO
    {
        [SerializeField] private AShooterFactory_SO shooterFactory;
        [SerializeField] private AFeederFactory_SO feederFactory;
        [SerializeField] private AReceiverFactory_SO receiverFactory;

        public override IWeaponMechanism CreateWeaponMechanism(ProjectilePool_MB projectilePool, Transform muzzle, APositionProvider_MB aimPositionProvider)
        {
            IShooter shooter = shooterFactory.CreateShooter(projectilePool);
            IFeeder feeder = feederFactory.CreateFeeder();
            IReceiver receiver = receiverFactory.CreateReceiver(shooter, feeder);

            return new FeederReceiverWeaponMechanism(feeder, receiver, muzzle, aimPositionProvider);
        }
    }
}