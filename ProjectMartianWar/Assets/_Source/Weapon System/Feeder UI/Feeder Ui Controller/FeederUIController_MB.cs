using UnityEngine;
using WeaponSystem.WeaponMechanism.WeaponController;

namespace WeaponSystem.Feeder.UI
{
    public class FeederUIController_MB : MonoBehaviour
    {
        [SerializeField] private FeederUI_MB feederUI;
        [SerializeField] private WeaponController_MB weaponController;

        private void Start()
        {
            feederUI.DisplayFeeder(weaponController);
        }
    }
}