using System;
using UnityEngine;
using WeaponSystem.Feeder;
using WeaponSystem.Shooter;

namespace WeaponSystem.Receiver.Implementations
{
    internal abstract class AAutomaticReceiver : IReceiver
    {
        private readonly IShooter _shooter;
        private readonly IFeeder _feeder;
        private readonly int _rateOfFire;

        public AAutomaticReceiver(IShooter shooter, IFeeder feeder, int rateOfFire)
        {
            _shooter = shooter ?? throw new ArgumentNullException(nameof(shooter));
            _feeder = feeder ?? throw new ArgumentNullException(nameof(feeder));
            _rateOfFire = rateOfFire;
        }

        private bool _isTriggerPulled;
        private bool _isDischarging;
        private bool _isCharged;
        private bool _isRecharging;
        private float _chargingTimer;
        Vector3 _muzzlePosition;
        Quaternion _muzzleRotation;

        private float ShotDelay { get => 60.0f / _rateOfFire; }

        protected abstract bool IsDischargingAutomatically { get; }

        public void FunctioningTick(Vector3 muzzlePosition, Quaternion muzzleRotation)
        {
            _muzzlePosition = muzzlePosition;
            _muzzleRotation = muzzleRotation;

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

        public void PullTheTrigger()
        {
            if (_isTriggerPulled)
                return;
            _isTriggerPulled = true;
            _isDischarging = true;
        }

        public void ReleaseTheTrigger()
        {
            _isTriggerPulled = false;
            _isDischarging = false;
        }

        public void Charge()
        {
            _chargingTimer = 0.0f;

            if (_feeder.LoadedAmmunitionCount >= 1)
            {
                _feeder.Remove(1);
                _isCharged = true;
            }

            _isRecharging = false;
        }

        private void Discharge()
        {
            _shooter.Shoot(_muzzlePosition, _muzzleRotation);

            _isCharged = false;
            _isDischarging = IsDischargingAutomatically;

            if (_feeder.LoadedAmmunitionCount >= 1)
            {
                _isRecharging = true;
            }
        }
    }
}
