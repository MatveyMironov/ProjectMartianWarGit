using UnityEngine;
using WeaponSystem.WeaponController;

namespace WeaponSystem.Feeder.UI
{
    public class FeederUIController_MB : MonoBehaviour
    {
        [SerializeField] private FeederUI_MB feederUI;
        [SerializeField] private WeaponController_MB weaponController;

        private void Awake()
        {
            weaponController.OnWeaponEquiped += feederUI.DisplayFeeder;
        }
    }
}