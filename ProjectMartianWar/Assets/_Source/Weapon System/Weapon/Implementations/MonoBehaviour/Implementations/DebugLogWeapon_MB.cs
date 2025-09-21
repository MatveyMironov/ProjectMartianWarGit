using System;
using UnityEngine;

namespace WeaponSystem.Weapon.Implementations.MonoBeahaviourImplementation.Implementations
{
    public class DebugLogWeapon_MB : AWeapon_MB
    {
        private bool _isTriggerPulled;
        private bool _isReloading;

        public override int LoadedAmmunitionCount { get; }
        public override event Action<int> OnLoadedAmmunitionCountChanged;

        public override void PullTheTrigger()
        {
            if (_isTriggerPulled)
                return;
            _isTriggerPulled = true;

            Debug.Log("Pull The Trigger");
        }

        public override void ReleaseTheTrigger()
        {
            if (!_isTriggerPulled)
                return;
            _isTriggerPulled = false;

            Debug.Log("Release The Trigger");
        }

        public override void StartReload()
        {
            if (_isReloading)
                return;
            _isReloading = true;

            Debug.Log("Start Reload");
        }

        public override void FinishReload()
        {
            if (!_isReloading)
                return;
            _isReloading = false;

            Debug.Log("Finish Reload");
        }

        public override void Charge()
        {
            Debug.Log("Charge");
        }
    }
}