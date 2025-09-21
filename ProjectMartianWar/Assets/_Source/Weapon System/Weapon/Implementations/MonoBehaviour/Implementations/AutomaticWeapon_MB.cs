using PositionProvider;
using UnityEngine;
using WeaponSystem.Feeder;
using WeaponSystem.Feeder.FeederFactory;
using WeaponSystem.Receiver;
using WeaponSystem.Receiver.Implementations;
using WeaponSystem.Shooter;
using WeaponSystem.Shooter.ShooterFactory;

namespace WeaponSystem.Weapon.Implementations.MonoBeahaviourImplementation.Implementations
{
    public class AutomaticWeapon_MB : AWeapon_MB
    {
        [SerializeField] private Transform muzzle;
        [SerializeField] private APositionProvider_MB aimPositionProvider;

        [Header("Mechanics")]
        [Tooltip("Shots per minute")]
        [SerializeField] private int rateOfFire;
        [SerializeField] private AShooterFactory_SO shooter;
        [SerializeField] private AFeederFactory_SO feeder;

        private IShooter _shooter;
        private IFeeder _feeder;
        private IReceiver _receiver;

        private void Start()
        {
            _shooter = shooter.CreateShooter();
            _feeder = feeder.CreateFeeder();
            _receiver = new FullyAutomaticReceiver(rateOfFire, _shooter, _feeder);
        }

        private void Update()
        {
            Vector3 muzzlePosition = muzzle.position;
            Vector3 muzzleDirection = (aimPositionProvider.Position - muzzlePosition).normalized;
            Quaternion muzzleRotation = Quaternion.LookRotation(muzzleDirection, Vector3.up);
            _receiver?.FunctioningTick(muzzlePosition, muzzleRotation);
        }

        public override void PullTheTrigger()
        {
            _receiver?.PullTheTrigger();
        }

        public override void ReleaseTheTrigger()
        {
            _receiver?.ReleaseTheTrigger();
        }

        public override void StartReload()
        {
            _feeder?.StartReload();
        }

        public override void FinishReload()
        {
            _feeder.FinishReload();
        }

        public override void Charge()
        {
            _receiver?.Charge();
        }
    }
}
