using System;
using WeaponSystem.WeaponEquiper;

namespace WeaponSystem.WeaponSelector
{
    internal class WeaponSelector : IWeaponSelector
    {
        private readonly IWeaponEquiper _weaponEquiper;

        private readonly Weapon.Weapon[] _weapons;

        public WeaponSelector(IWeaponEquiper weaponEquiper, int weaponSlots)
        {
            _weaponEquiper = weaponEquiper ?? throw new ArgumentNullException(nameof(weaponEquiper));
            _weapons = new Weapon.Weapon[weaponSlots];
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

        public void SetWeaponToSlot(Weapon.Weapon weaponData, int slot)
        {
            if (slot < 0 || slot >= _weapons.Length)
                return;

            _weapons[slot] = weaponData;

            if (SelectedWeaponSlot == slot)
                _weaponEquiper.EquipWeapon(weaponData);
        }
    }
}
