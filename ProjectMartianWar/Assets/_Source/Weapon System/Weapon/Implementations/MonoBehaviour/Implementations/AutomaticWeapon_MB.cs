using PositionProvider;
using System;
using UnityEngine;
using WeaponSystem.Feeder;
using WeaponSystem.Feeder.FeederFactory;
using WeaponSystem.Receiver;
using WeaponSystem.Receiver.ReceiverFactory;
using WeaponSystem.Shooter;
using WeaponSystem.Shooter.ShooterFactory;

namespace WeaponSystem.Weapon.Implementations.MonoBeahaviourImplementation.Implementations
{
    public class AutomaticWeapon_MB : AWeapon_MB
    {
        [SerializeField] private Transform muzzle;
        [SerializeField] private APositionProvider_MB aimPositionProvider;

        [Header("Mechanics")]
        [SerializeField] private AShooterFactory_SO shooter;
        [SerializeField] private AFeederFactory_SO feeder;
        [SerializeField] private AReceiverFactory_SO receiver;

        private IShooter _shooter;
        private IFeeder _feeder;
        private IReceiver _receiver;

        public override int LoadedAmmunitionCount { get => (_feeder != null) ? _feeder.LoadedAmmunitionCount : 0; }
        public override event Action<int> OnLoadedAmmunitionCountChanged;
        /*
        {
            add => _feeder.OnLoadedAmmunitionCountChanged += value;
            remove => _feeder.OnLoadedAmmunitionCountChanged -= value;
        }*/

        private void Start()
        {
            _shooter = shooter.CreateShooter();
            _feeder = feeder.CreateFeeder();
            _receiver = receiver.CreateReceiver(_shooter, _feeder);

            _feeder.OnLoadedAmmunitionCountChanged += OnLoadedAmmunitionCountChanged;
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

        public void Empty()
        {
            _feeder.Empty();
        }

        public override void Charge()
        {
            _receiver?.Charge();
        }
    }
}
