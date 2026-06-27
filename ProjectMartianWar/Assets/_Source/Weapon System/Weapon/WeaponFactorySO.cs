using PositionProvider;
using UnityEngine;
using WeaponSystem.WeaponMechanism;

namespace WeaponSystem.Weapon
{
    [CreateAssetMenu(fileName = "New Weapon", menuName = "Weapon System/Weapon")]
    public class WeaponFactorySO : ScriptableObject
    {
        [SerializeField] private AWeaponMechanismFactorySO weaponMechanismFactory;

        [Space]
        [SerializeField] private AnimatorOverrideController weaponAnimatorOverrideController;
        [SerializeField] private GameObject weaponViewPrefab;
        [SerializeField] private Vector3 muzzlePosition;

        [Header("Left hand grip")]
        [SerializeField] private Vector3 leftHandTargetPosition;
        [SerializeField] private Vector3 leftHandTargetRotation;

        public Weapon CreateWeapon(Transform weaponRoot, IPositionProvider aimPositionProvider)
        {
            GameObject weaponView = Instantiate(weaponViewPrefab, weaponRoot);
            IWeaponMechanism weaponMechanism = weaponMechanismFactory.CreateWeaponMechanism(weaponView.transform, aimPositionProvider); //TODO: muzzle from weapon view
            return new Weapon(weaponMechanism, weaponAnimatorOverrideController, weaponView, muzzlePosition, leftHandTargetPosition, leftHandTargetRotation);
        }
    }
}