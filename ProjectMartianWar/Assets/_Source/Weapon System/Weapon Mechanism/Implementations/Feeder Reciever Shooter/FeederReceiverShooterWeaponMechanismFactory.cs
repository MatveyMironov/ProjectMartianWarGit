using PositionProvider;
using UnityEngine;
using WeaponSystem.Feeder;
using WeaponSystem.Feeder.FeederFactory;
using WeaponSystem.Receiver;
using WeaponSystem.Shooter;

namespace WeaponSystem.WeaponMechanism.Implementations
{
    [CreateAssetMenu(fileName = "New Feeder Receiver Shooter Weapon Mechanism SO", menuName = "Weapon System/Weapon Mechanism/Feeder Receiver Shooter")]
    public class FeederReceiverShooterWeaponMechanismFactory : AWeaponMechanismFactory_SO
    {
        [SerializeField] private AShooterFactorySO shooterFactory;
        [SerializeField] private AFeederFactory_SO feederFactory;
        [SerializeField] private AReceiverFactorySO receiverFactory;

        public override IWeaponMechanism CreateWeaponMechanism(Transform muzzle, IPositionProvider aimPositionProvider)
        {
            IFeeder feeder = feederFactory.CreateFeeder();
            IShooter shooter = shooterFactory.CreateShooter(muzzle, aimPositionProvider);
            IReceiver receiver = receiverFactory.CreateReceiver(shooter, feeder);

            return new FeederReceiverWeaponMechanism(feeder, receiver);
        }
    }
}