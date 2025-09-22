using UnityEngine;
using UnityEngine.InputSystem;

namespace WeaponSystem.WeaponSelector.InputListener
{
    public class WeaponSelectorInputListener : MonoBehaviour
    {
        [SerializeField] private WeaponSelector_MB weaponSelector;

        public void OnEquipWeapon1(InputValue value)
        {
            if (value.isPressed)
            {
                weaponSelector.SelectWeaponFromSlot(0);
            }
        }

        public void OnEquipWeapon2(InputValue value)
        {
            if (value.isPressed)
            {
                weaponSelector.SelectWeaponFromSlot(1);
            }
        }

        public void OnEquipPreviousWeapon(InputValue value)
        {
            if (value.isPressed)
            {
                if (weaponSelector.SelectedWeaponSlot <= 0)
                {
                    weaponSelector.SelectWeaponFromSlot(weaponSelector.WeaponSlots);
                }
                else
                {
                    weaponSelector.SelectWeaponFromSlot(weaponSelector.SelectedWeaponSlot - 1);
                }
            }
        }

        public void OnEquipNextWeapon(InputValue value)
        {
            if (value.isPressed)
            {
                if (weaponSelector.SelectedWeaponSlot <= 0 || weaponSelector.SelectedWeaponSlot >= weaponSelector.WeaponSlots - 1)
                {
                    weaponSelector.SelectWeaponFromSlot(0);
                }
                else
                {
                    weaponSelector.SelectWeaponFromSlot(weaponSelector.SelectedWeaponSlot + 1);
                }
            }
        }
    }
}