using PositionProvider;
using UnityEngine;
using WeaponSystem.WeaponController;
using WeaponSystem.WeaponData;
using WeaponSystem.WeaponMechanism;

namespace WeaponSystem.WeaponEquiper
{
    public class WeaponEquiper_MB : MonoBehaviour
    {
        [SerializeField] private WeaponController_MB weaponController;
        [SerializeField] private WeaponData_SO weaponData;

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

        private IWeaponMechanism _weaponMechanism;

        private void Start()
        {
            _weaponMechanism = weaponData.WeaponMechanismFactory.CreateWeaponMechanism(muzzle, aimPositionProvider);
            weaponController.ControlWeapon(_weaponMechanism);
            muzzle.localPosition = weaponData.MuzzlePosition;
            Instantiate(weaponData.WeaponView, gripPoint);
            animator.runtimeAnimatorController = weaponData.WeaponAnimatorOverrideController;
            leftHandGripTarget.localPosition = weaponData.LeftHandRigTargetPosition;
            leftHandGripTarget.localEulerAngles = weaponData.LeftHandRigTargetRotationEuler;
        }
    }
}