using UnityEngine;
using WeaponSystem.WeaponEquiper;

namespace WeaponSystem.WeaponSelector
{
    public class WeaponSelectorMB : MonoBehaviour, IWeaponSelector
    {
        [SerializeField] private WeaponEquipeMB weaponEquiper;
        [SerializeField] private int weaponSlots;

        private IWeaponSelector _weaponSelector;
        private IWeaponSelector WeaponSelector
        {
            get
            {
                return _weaponSelector ??= new WeaponSelector(weaponEquiper, weaponSlots);
            }
        }

        public int SelectedWeaponSlot => WeaponSelector.SelectedWeaponSlot;
        public int WeaponSlots => WeaponSelector.WeaponSlots;

        public void SelectWeaponFromSlot(int slot) => WeaponSelector.SelectWeaponFromSlot(slot);
        public void SetWeaponToSlot(Weapon.Weapon weapon, int slot) => WeaponSelector.SetWeaponToSlot(weapon, slot);
    }
}