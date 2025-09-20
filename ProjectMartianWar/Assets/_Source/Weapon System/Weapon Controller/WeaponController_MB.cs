using UnityEngine;
using WeaponSystem.Weapon.Implementations.MonoBeahaviourImplementation;

namespace WeaponSystem.Weapon.WeaponController
{
    public class WeaponController_MB : MonoBehaviour
    {
        [SerializeField] private AWeapon_MB weapon;

        public void PullTheTrigger() => weapon.PullTheTrigger();

        public void ReleaseTheTrigger() => weapon.ReleaseTheTrigger();

        public void StartReload() => weapon.StartReload();

        public void FinishReload() => weapon.FinishReload();

        public void Charge() => weapon.Charge();
    }
}