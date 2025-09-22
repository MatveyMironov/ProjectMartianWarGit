using UnityEngine;
using WeaponSystem.WeaponEquiper;

namespace WeaponSystem.WeaponSelector
{
    public class WeaponSelector_MB : MonoBehaviour, IWeaponSelector
    {
        [SerializeField] private WeaponEquiper_MB weaponEquiper;
        [SerializeField] private int weaponSlots;

        private IWeaponSelector _weaponSelector;

        private IWeaponSelector WeaponSelector
        {
            get
            {
                _weaponSelector ??= new WeaponSelector(weaponEquiper, weaponSlots);
                return _weaponSelector;
            }
        }

        public int SelectedWeaponSlot => WeaponSelector.SelectedWeaponSlot;
        public int WeaponSlots => WeaponSelector.WeaponSlots;

        public void SelectWeaponFromSlot(int slot) => WeaponSelector.SelectWeaponFromSlot(slot);
        public void SetWeaponToSlot(WeaponData.WeaponData weapon, int slot) => WeaponSelector.SetWeaponToSlot(weapon, slot);
    }
}