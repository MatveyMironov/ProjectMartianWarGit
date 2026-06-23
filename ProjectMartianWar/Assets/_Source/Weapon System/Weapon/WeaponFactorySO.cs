using PositionProvider;
using UnityEngine;
using WeaponSystem.WeaponMechanism;

namespace WeaponSystem.Weapon
{
    [CreateAssetMenu(fileName = "New Weapon SO", menuName = "Weapon System/Weapon")]
    public class WeaponFactorySO : ScriptableObject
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

        public Weapon CreateWeapon(Transform weaponRoot, IPositionProvider aimPositionProvider)
        {
            GameObject weaponView = Instantiate(weaponViewPrefab, weaponRoot);
            IWeaponMechanism weaponMechanism = weaponMechanismFactory.CreateWeaponMechanism(weaponView.transform, aimPositionProvider); //TODO: muzzle from weapon view
            return new Weapon(weaponMechanism, weaponAnimatorOverrideController, weaponView, muzzlePosition, leftHandRigTargetPosition, leftHandRigTargetRotationEuler);
        }
    }
}