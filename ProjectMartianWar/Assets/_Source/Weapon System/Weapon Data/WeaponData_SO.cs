using UnityEngine;
using WeaponSystem.WeaponMechanism.WeaponMechanismFactory;

namespace WeaponSystem.WeaponData
{
    [CreateAssetMenu(fileName = "New Weapon Data SO", menuName = "Weapon System/Weapon Data")]
    public class WeaponData_SO : ScriptableObject
    {
        [Header("Mechanism")]
        [SerializeField] private AWeaponMechanismFactory_SO weaponMechanismFactory;

        [Header("Animator")]
        [SerializeField] private AnimatorOverrideController weaponAnimatorOverrideController;

        [Header("View")]
        [SerializeField] private GameObject weaponView;

        [Header("Muzzle")]
        [SerializeField] private Vector3 muzzlePosition;

        [Header("Left Hand Grip")]
        [SerializeField] private Vector3 leftHandRigTargetPosition;
        [SerializeField] private Vector3 leftHandRigTargetRotationEuler;

        public AWeaponMechanismFactory_SO WeaponMechanismFactory { get => weaponMechanismFactory; }
        public AnimatorOverrideController WeaponAnimatorOverrideController { get => weaponAnimatorOverrideController; }
        public GameObject WeaponView { get => weaponView; }
        public Vector3 MuzzlePosition { get => muzzlePosition; }
        public Vector3 LeftHandRigTargetPosition { get => leftHandRigTargetPosition; }
        public Vector3 LeftHandRigTargetRotationEuler { get => leftHandRigTargetRotationEuler; }
    }
}