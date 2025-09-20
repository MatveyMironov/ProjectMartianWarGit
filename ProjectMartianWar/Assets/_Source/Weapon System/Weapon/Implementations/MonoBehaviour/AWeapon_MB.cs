using UnityEngine;

namespace WeaponSystem.Weapon.Implementations.MonoBeahaviourImplementation
{
    public abstract class AWeapon_MB : MonoBehaviour, IWeapon
    {
        public abstract void FinishReload();
        public abstract void PullTheTrigger();
        public abstract void ReleaseTheTrigger();
        public abstract void StartReload();
        public abstract void Charge();
    }
}