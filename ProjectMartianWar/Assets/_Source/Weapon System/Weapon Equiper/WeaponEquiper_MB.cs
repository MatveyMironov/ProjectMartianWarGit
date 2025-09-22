using PositionProvider;
using UnityEngine;
using WeaponSystem.WeaponController;
using WeaponSystem.WeaponData.WeaponDataFactory;

namespace WeaponSystem.WeaponEquiper
{
    public class WeaponEquiper_MB : MonoBehaviour
    {
        [SerializeField] private WeaponController_MB weaponController;
        [SerializeField] private WeaponDataFactory_SO weaponDataFactory;

        [Header("Mechanism")]
        [SerializeField] private APositionProvider_MB aimPositionProvider;

        [Header("Animator")]
        [SerializeField] private Animator animator;

        [Header("View")]
        [SerializeField] private Transform gripPoint;

        [Header("Muzzle")]
        [SerializeField] private Transform muzzle;

        [Header("Left Hand Grip")]
        [SerializeField] private Transform leftHandGripTarget;

        private void Start()
        {
            // Create Weapon
            WeaponData.WeaponData weaponData = weaponDataFactory.CreateWeaponData(muzzle, aimPositionProvider, gripPoint);

            // Control Weapon
            weaponController.ControlWeapon(weaponData.WeaponMechanism);

            // Muzzle
            muzzle.localPosition = weaponData.MuzzlePosition;

            // Animator Override Controller
            animator.runtimeAnimatorController = weaponData.WeaponAnimatorOverrideController;

            // Left Hand Grip Rig
            leftHandGripTarget.localPosition = weaponData.LeftHandRigTargetPosition;
            leftHandGripTarget.localEulerAngles = weaponData.LeftHandRigTargetRotationEuler;
        }
    }
}