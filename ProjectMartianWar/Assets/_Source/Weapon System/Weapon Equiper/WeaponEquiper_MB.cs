using UnityEngine;
using WeaponSystem.Feeder.UI;
using WeaponSystem.WeaponController;

namespace WeaponSystem.WeaponEquiper
{
    public class WeaponEquiper_MB : MonoBehaviour, IWeaponEquiper
    {
        [Header("Muzzle")]
        [SerializeField] private Transform muzzle;

        [Header("Controller")]
        [SerializeField] private WeaponController_MB weaponController;

        [Header("Animator")]
        [SerializeField] private Animator animator;

        [Header("Left Hand Grip")]
        [SerializeField] private Transform leftHandGripTarget;

        [Header("Weapon UI")]
        [SerializeField] private FeederUI_MB feederUI;

        private WeaponData.WeaponData _equipedWeapon;

        public void EquipWeapon(WeaponData.WeaponData weapon)
        {
            _equipedWeapon?.WeaponView.SetActive(false);

            // Control Weapon
            weaponController.ControledWeaponMechanism = weapon.WeaponMechanism;

            // Muzzle
            muzzle.localPosition = weapon.MuzzlePosition;

            // Animator Override Controller
            animator.runtimeAnimatorController = weapon.WeaponAnimatorOverrideController;

            // Left Hand Grip Rig
            leftHandGripTarget.localPosition = weapon.LeftHandRigTargetPosition;
            leftHandGripTarget.localEulerAngles = weapon.LeftHandRigTargetRotationEuler;

            // UI
            feederUI.DisplayFeeder(weapon.WeaponMechanism);

            // View
            weapon.WeaponView.SetActive(true);

            _equipedWeapon = weapon;
        }
    }
}