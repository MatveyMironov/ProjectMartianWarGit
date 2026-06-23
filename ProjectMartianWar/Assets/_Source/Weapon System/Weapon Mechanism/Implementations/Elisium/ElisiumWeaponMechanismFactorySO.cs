using PositionProvider;
using UnityEngine;
using WeaponSystem.Feeder;
using WeaponSystem.Feeder.FeederFactory;
using WeaponSystem.Receiver;
using WeaponSystem.Shooter.Implementations.Simple;
using WeaponSystem.Shot;

namespace WeaponSystem.WeaponMechanism.Implementations.Elisium
{
    [CreateAssetMenu(fileName = "New Elisium Weapon Mechanism", menuName = "Weapon System/Weapon Mechanism/Elisium")]
    public class ElisiumWeaponMechanismFactorySO : AWeaponMechanismFactory_SO
    {
        [SerializeField] private AFeederFactory_SO feederFactory;
        [SerializeField] private AReceiverFactorySO receiverFactory;

        [SerializeField] private ProjectilePoolSO projectilePool;
        [SerializeField] private float projectileSpeed;
        [SerializeField] private LayerMask projectileHitableLayers;
        [SerializeField] private float projectileDeathDelay;
        [SerializeField] private TrailRendererConfiguration trailRendererConfiguration;
        [SerializeField] private float projectileStopDelay;
        [SerializeField] private float explosionOffset;

        [SerializeField] private int damagePoints;

        [SerializeField] private AShotSO explosion;

        public override IWeaponMechanism CreateWeaponMechanism(Transform muzzle, IPositionProvider aimPositionProvider)
        {
            IFeeder feeder = feederFactory.CreateFeeder();
            PoolProjectileSpawner projectileSpawner = new(projectilePool);
            ElisiumShot shot = new(projectileSpawner,
                                   projectileSpeed,
                                   projectileHitableLayers,
                                   projectileDeathDelay,
                                   damagePoints,
                                   trailRendererConfiguration,
                                   projectileStopDelay,
                                   explosionOffset, 
                                   explosion);
            SimpleShooter shooter = new(shot, muzzle, aimPositionProvider);
            IReceiver receiver = receiverFactory.CreateReceiver(shooter, feeder);

            return new ElisiumWeaponMechanism(feeder,
                                              receiver,
                                              shot);
        }
    }
}