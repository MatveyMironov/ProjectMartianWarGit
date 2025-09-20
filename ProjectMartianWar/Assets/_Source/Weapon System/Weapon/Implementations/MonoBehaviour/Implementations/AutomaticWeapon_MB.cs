using PositionProvider;
using UnityEngine;
using WeaponSystem.Shooter;
using WeaponSystem.Shooter.Implementations;

namespace WeaponSystem.Weapon.Implementations.MonoBeahaviourImplementation.Implementations
{
    public class AutomaticWeapon_MB : AWeapon_MB
    {
        [SerializeField] private GameObject projectile;
        [SerializeField] private Transform muzzle;
        [SerializeField] private APositionProvider_MB aimPositionProvider;

        [Header("Mechanics")]
        [Tooltip("Shots per minute")]
        [SerializeField] private int rateOfFire;
        [SerializeField] private int magazineCapacity;
        [SerializeField] private MultipleProjectileRingShooter.RingConfiguration ringConfiguration;

        private bool _isTriggerPulled;
        private bool _isDischarging;
        private bool _isCharged;
        private bool _isRecharging;

        private float _chargingTimer;

        private float ShotDelay { get => 60.0f / rateOfFire; }

        public int LoadedAmmunition { get; private set; }

        private IShooter _shooter;

        private void Start()
        {
            _shooter = new MultipleProjectileRingShooter(projectile, ringConfiguration);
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
            LoadedAmmunition = 0;
        }

        public override void FinishReload()
        {
            LoadedAmmunition = magazineCapacity;
        }

        public override void Charge()
        {
            _chargingTimer = 0.0f;

            if (LoadedAmmunition >= 1)
            {
                LoadedAmmunition--;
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

            if (LoadedAmmunition >= 1)
            {
                _isRecharging = true;
            }
        }
    }
}
