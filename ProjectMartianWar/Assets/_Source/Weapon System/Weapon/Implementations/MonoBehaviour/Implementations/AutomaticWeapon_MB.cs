using PositionProvider;
using UnityEngine;
using WeaponSystem.Feeder;
using WeaponSystem.Feeder.Implementations;
using WeaponSystem.Shooter;
using WeaponSystem.Shooter.Implementations;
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
        [SerializeField] private int magazineCapacity;
        [SerializeField] private AShooterFactory_SO shooter;

        private bool _isTriggerPulled;
        private bool _isDischarging;
        private bool _isCharged;
        private bool _isRecharging;

        private float _chargingTimer;

        private float ShotDelay { get => 60.0f / rateOfFire; }

        private IShooter _shooter;
        private IFeeder _feeder;

        private void Start()
        {
            _shooter = shooter.CreateShooter();
            _feeder = new FullyReloadedFeeder(magazineCapacity);
        }

        private void Update()
        {
            if (_isDischarging)
                if (_isCharged)
                    Discharge();

            if (_isRecharging)
            {
                _chargingTimer += Time.deltaTime;
                if (_chargingTimer >= ShotDelay)
                    Charge();
            }
        }

        public override void PullTheTrigger()
        {
            if (_isTriggerPulled)
                return;
            _isTriggerPulled = true;
            _isDischarging = true;
        }

        public override void ReleaseTheTrigger()
        {
            _isTriggerPulled = false;
            _isDischarging = false;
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
            _chargingTimer = 0.0f;

            if (_feeder.StoredAmmunition >= 1)
            {
                _feeder.Remove(1);
                _isCharged = true;
            }

            _isRecharging = false;
        }

        private void Discharge()
        {
            Vector3 muzzlePosition = muzzle.position;
            Vector3 muzzleDirection = (aimPositionProvider.Position - muzzlePosition).normalized;
            Quaternion muzzleRotation = Quaternion.LookRotation(muzzleDirection, Vector3.up);
            _shooter.Shoot(muzzlePosition, muzzleRotation);

            _isCharged = false;
            _isDischarging = false;

            if (_feeder.StoredAmmunition >= 1)
            {
                _isRecharging = true;
            }
        }
    }
}
