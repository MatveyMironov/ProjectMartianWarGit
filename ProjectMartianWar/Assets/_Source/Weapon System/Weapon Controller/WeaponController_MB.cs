using System;
using UnityEngine;
using WeaponSystem.Feeder;
using WeaponSystem.Feeder.UI;
using WeaponSystem.Weapon.Implementations.MonoBeahaviourImplementation;

namespace WeaponSystem.Weapon.WeaponController
{
    public class WeaponController_MB : MonoBehaviour, IFeederExposedData
    {
        [SerializeField] private AWeapon_MB weapon;
        [SerializeField] private FeederUI_MB feederUIController;

        public int LoadedAmmunitionCount => weapon.LoadedAmmunitionCount;

        public event Action<int> OnLoadedAmmunitionCountChanged
        {
            add => weapon.OnLoadedAmmunitionCountChanged += value;
            remove => weapon.OnLoadedAmmunitionCountChanged -= value;
        }

        public void PullTheTrigger() => weapon.PullTheTrigger();

        public void ReleaseTheTrigger() => weapon.ReleaseTheTrigger();

        public void StartReload() => weapon.StartReload();

        public void FinishReload() => weapon.FinishReload();

        public void Charge() => weapon.Charge();
    }
}