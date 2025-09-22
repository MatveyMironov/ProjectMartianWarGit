using System;
using System.Collections.Generic;
using WeaponSystem.WeaponEquiper;

namespace WeaponSystem.WeaponSelector
{
    internal class WeaponSelector : IWeaponSelector
    {
        private readonly IWeaponEquiper _weaponEquiper;

        private readonly WeaponData.WeaponData[] _weapons;

        public WeaponSelector(IWeaponEquiper weaponEquiper, int weaponSlots)
        {
            _weaponEquiper = weaponEquiper ?? throw new ArgumentNullException(nameof(weaponEquiper));
            _weapons = new WeaponData.WeaponData[weaponSlots];
        }

        public int SelectedWeaponSlot { get; private set; } = -1;
        public int WeaponSlots { get => _weapons.Length; }

        public void SelectWeaponFromSlot(int slot)
        {
            if (slot < 0 || slot >= _weapons.Length)
                return;

            if (SelectedWeaponSlot == slot)
                return;

            if (_weapons[slot] == null)
                return;

            SelectedWeaponSlot = slot;
            _weaponEquiper.EquipWeapon(_weapons[SelectedWeaponSlot]);
        }

        public void SetWeaponToSlot(WeaponData.WeaponData weaponData, int slot)
        {
            if (slot < 0 || slot >= _weapons.Length)
                return;

            _weapons[slot] = weaponData;

            if (SelectedWeaponSlot == slot)
                _weaponEquiper.EquipWeapon(weaponData);
        }
    }
}
