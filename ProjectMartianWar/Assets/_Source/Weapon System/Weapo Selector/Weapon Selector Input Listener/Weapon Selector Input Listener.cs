using UnityEngine;
using UnityEngine.InputSystem;

namespace WeaponSystem.WeaponSelector.InputListener
{
    public class WeaponSelectorInputListener : MonoBehaviour
    {
        [SerializeField] private WeaponSelectorMB weaponSelector;

        public void OnEquipWeapon1(InputValue value)
        {
            if (value.isPressed)
            {
                //Debug.Log("Equip weapon 1 input");
                weaponSelector.SelectWeaponFromSlot(0);
            }
        }

        public void OnEquipWeapon2(InputValue value)
        {
            if (value.isPressed)
            {
                //Debug.Log("Equip weapon 2 input");
                weaponSelector.SelectWeaponFromSlot(1);
            }
        }

        public void OnEquipPreviousWeapon(InputValue value)
        {
            if (value.isPressed)
            {
                //Debug.Log("Equip previous weapon input");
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
                //Debug.Log("Equip next weapon input");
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