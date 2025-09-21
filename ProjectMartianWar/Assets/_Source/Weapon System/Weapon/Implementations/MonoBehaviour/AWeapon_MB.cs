using System;
using UnityEngine;
using WeaponSystem.Feeder;

namespace WeaponSystem.Weapon.Implementations.MonoBeahaviourImplementation
{
    public abstract class AWeapon_MB : MonoBehaviour, IWeapon, IFeederExposedData
    {
        public abstract int LoadedAmmunitionCount { get; }
        public abstract event Action<int> OnLoadedAmmunitionCountChanged;

        public abstract void FinishReload();
        public abstract void PullTheTrigger();
        public abstract void ReleaseTheTrigger();
        public abstract void StartReload();
        public abstract void Charge();
    }
}