using PositionProvider;
using ProjectileSystem.ProjectilePool;
using UnityEngine;
using WeaponSystem.WeaponData.WeaponDataFactory;

namespace WeaponSystem.WeaponSelector.SelectableWeaponsCreator
{
    public class SelectableWeaponsCreater_MB : MonoBehaviour
    {
        [SerializeField] private WeaponSelector_MB weaponSelector;

        [SerializeField] private WeaponDataFactory_SO weaponDataFactory1;
        [SerializeField] private WeaponDataFactory_SO weaponDataFactory2;

        [Header("Weapon References")]
        [SerializeField] private ProjectilePool_MB projectilePool;
        [SerializeField] private Transform muzzle;
        [SerializeField] private APositionProvider_MB aimPositionProvider;
        [SerializeField] private Transform gripPoint;

        private void Start()
        {
            WeaponData.WeaponData weapon1 = weaponDataFactory1.CreateWeaponData(projectilePool, muzzle, aimPositionProvider, gripPoint);
            weapon1.WeaponView.SetActive(false);
            weaponSelector.SetWeaponToSlot(weapon1, 0);

            WeaponData.WeaponData weapon2 = weaponDataFactory2.CreateWeaponData(projectilePool, muzzle, aimPositionProvider, gripPoint);
            weapon2.WeaponView.SetActive(false);
            weaponSelector.SetWeaponToSlot(weapon2, 1);
        }
    }
}
