using PositionProvider;
using UnityEngine;
using WeaponSystem.WeaponController;
using WeaponSystem.WeaponMechanism;
using WeaponSystem.WeaponMechanism.WeaponMechanismFactory;

namespace WeaponSystem.WeaponEquiper
{
    public class WeaponEquiper_MB : MonoBehaviour
    {
        [SerializeField] private WeaponController_MB weaponController;

        [Header("Weapon")]
        [SerializeField] private AWeaponMechanismFactory_SO weaponMechanismFactory;
        [SerializeField] private APositionProvider_MB aimPositionProvider;

        [Header("Animator")]
        [SerializeField] private Animator animator;
        [SerializeField] private AnimatorOverrideController weaponAnimatorOverrideController;

        [Header("View")]
        [SerializeField] private GameObject weaponView;
        [SerializeField] private Transform gripPoint;

        [Header("Muzzle")]
        [SerializeField] private Transform muzzle;
        [SerializeField] private Vector3 muzzlePosition;

        [Header("Left Hand Grip")]
        [SerializeField] private Transform leftHandGripTarget;
        [SerializeField] private Vector3 leftHandRigTargetPosition;
        [SerializeField] private Vector3 leftHandRigTargetRotationEuler;

        private IWeaponMechanism _weaponMechanism;

        private void Start()
        {
            _weaponMechanism = weaponMechanismFactory.CreateWeaponMechanism(muzzle, aimPositionProvider);
            weaponController.ControlWeapon(_weaponMechanism);
            muzzle.localPosition = muzzlePosition;
            Instantiate(weaponView, gripPoint);
            animator.runtimeAnimatorController = weaponAnimatorOverrideController;
            leftHandGripTarget.localPosition = leftHandRigTargetPosition;
            leftHandGripTarget.localEulerAngles = leftHandRigTargetRotationEuler;
        }
    }
}