using System;
using UnityEngine;
using WeaponSystem.WeaponMechanism;

namespace WeaponSystem.WeaponController
{
    public class WeaponController_MB : MonoBehaviour
    {
        private IWeaponMechanism _weaponMechanism;

        public bool ControlsWeapon { get => _weaponMechanism != null; }

        public event Action<IWeaponMechanism> OnWeaponEquiped;

        private void Update()
        {
            _weaponMechanism?.FunctioningTick();
        }

        public void ControlWeapon(IWeaponMechanism weaponMechanism)
        {
            _weaponMechanism = weaponMechanism;
            OnWeaponEquiped?.Invoke(weaponMechanism);
        }

        public void PullTheTrigger() => _weaponMechanism?.PullTheTrigger();

        public void ReleaseTheTrigger() => _weaponMechanism?.ReleaseTheTrigger();

        public void StartReload() => _weaponMechanism?.StartReload();

        public void FinishReload() => _weaponMechanism?.FinishReload();

        public void Charge() => _weaponMechanism?.Charge();
    }
}