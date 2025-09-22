using System;
using UnityEngine;
using WeaponSystem.WeaponMechanism;

namespace WeaponSystem.WeaponData
{
    public class WeaponData
    {
        public WeaponData(IWeaponMechanism weaponMechanism,
                          AnimatorOverrideController weaponAnimatorOverrideController,
                          GameObject weaponView,
                          Vector3 muzzlePosition,
                          Vector3 leftHandRigTargetPosition,
                          Vector3 leftHandRigTargetRotationEuler)
        {
            WeaponMechanism = weaponMechanism ?? throw new ArgumentNullException(nameof(weaponMechanism));
            WeaponAnimatorOverrideController = weaponAnimatorOverrideController != null ? weaponAnimatorOverrideController : throw new ArgumentNullException(nameof(weaponAnimatorOverrideController));
            WeaponView = weaponView != null ? weaponView : throw new ArgumentNullException(nameof(weaponView));
            MuzzlePosition = muzzlePosition;
            LeftHandRigTargetPosition = leftHandRigTargetPosition;
            LeftHandRigTargetRotationEuler = leftHandRigTargetRotationEuler;
        }

        public IWeaponMechanism WeaponMechanism { get; }
        public AnimatorOverrideController WeaponAnimatorOverrideController { get; }
        public GameObject WeaponView { get; }
        public Vector3 MuzzlePosition { get; }
        public Vector3 LeftHandRigTargetPosition { get; }
        public Vector3 LeftHandRigTargetRotationEuler { get; }
    }
}