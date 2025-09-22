namespace WeaponSystem.WeaponSelector
{
    public interface IWeaponSelector
    {
        public int SelectedWeaponSlot { get; }
        public int WeaponSlots { get; }
        public void SelectWeaponFromSlot(int slot);
        public void SetWeaponToSlot(WeaponData.WeaponData weapon, int slot);
    }
}
