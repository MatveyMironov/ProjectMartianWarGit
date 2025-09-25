using PositionProvider;
using ProjectileSystem.ProjectilePool;
using UnityEngine;
using WeaponSystem.WeaponMechanism;
using WeaponSystem.WeaponMechanism.WeaponMechanismFactory;

namespace WeaponSystem.WeaponData.WeaponDataFactory
{
    [CreateAssetMenu(fileName = "New Weapon Data SO", menuName = "Weapon System/Weapon Data")]
    public class WeaponDataFactory_SO : ScriptableObject
    {
        [Header("Mechanism")]
        [SerializeField] private AWeaponMechanismFactory_SO weaponMechanismFactory;

        [Header("Animator")]
        [SerializeField] private AnimatorOverrideController weaponAnimatorOverrideController;

        [Header("View")]
        [SerializeField] private GameObject weaponViewPrefab;

        [Header("Muzzle")]
        [SerializeField] private Vector3 muzzlePosition;

        [Header("Left Hand Grip")]
        [SerializeField] private Vector3 leftHandRigTargetPosition;
        [SerializeField] private Vector3 leftHandRigTargetRotationEuler;

        public WeaponData CreateWeaponData(ProjectilePool_MB projectilePool, Transform muzzle, APositionProvider_MB aimPositionProvider, Transform weaponRoot)
        {
            IWeaponMechanism weaponMechanism = weaponMechanismFactory.CreateWeaponMechanism(projectilePool, muzzle, aimPositionProvider);
            GameObject weaponView = Instantiate(weaponViewPrefab, weaponRoot);
            return new WeaponData(weaponMechanism, weaponAnimatorOverrideController, weaponView, muzzlePosition, leftHandRigTargetPosition, leftHandRigTargetRotationEuler);
        }
    }
}