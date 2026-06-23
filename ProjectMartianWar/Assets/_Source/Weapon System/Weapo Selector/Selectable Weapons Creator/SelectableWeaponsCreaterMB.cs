using PositionProvider;
using UnityEngine;
using WeaponSystem.Weapon;

namespace WeaponSystem.WeaponSelector.SelectableWeaponsCreator
{
    public class SelectableWeaponsCreaterMB : MonoBehaviour
    {
        [SerializeField] private WeaponSelectorMB weaponSelector;

        [SerializeField] private WeaponFactorySO weaponDataFactory1;
        [SerializeField] private WeaponFactorySO weaponDataFactory2;

        [Header("Weapon References")]
        [SerializeField] private Transform muzzle;
        [SerializeField] private APositionProviderMB aimPositionProvider;
        [SerializeField] private Transform gripPoint;

        private void Start()
        {
            Weapon.Weapon weapon1 = weaponDataFactory1.CreateWeapon(gripPoint, aimPositionProvider);
            weapon1.WeaponView.SetActive(false);
            weaponSelector.SetWeaponToSlot(weapon1, 0);

            Weapon.Weapon weapon2 = weaponDataFactory2.CreateWeapon(gripPoint, aimPositionProvider);
            weapon2.WeaponView.SetActive(false);
            weaponSelector.SetWeaponToSlot(weapon2, 1);
        }
    }
}