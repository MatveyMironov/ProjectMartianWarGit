using UnityEngine;
using WeaponSystem.WeaponMechanism;

namespace WeaponSystem.WeaponController
{
    public class WeaponController_MB : MonoBehaviour
    {
        public IWeaponMechanism ControledWeaponMechanism { get; set; }

        private void Update()
        {
            ControledWeaponMechanism?.FunctioningTick();
        }

        public void PullTheTrigger() => ControledWeaponMechanism?.PullTheTrigger();

        public void ReleaseTheTrigger() => ControledWeaponMechanism?.ReleaseTheTrigger();

        public void StartReload() => ControledWeaponMechanism?.StartReload();

        public void FinishReload() => ControledWeaponMechanism?.FinishReload();

        public void Charge() => ControledWeaponMechanism?.Charge();
    }
}