using PositionProvider;
using UnityEngine;

namespace WeaponSystem.WeaponMechanism
{
    //[CreateAssetMenu(fileName = "New Implementation Weapon Mechanism SO", menuName = "Weapon System/Weapon Mechanism/Implementation")]
    public abstract class AWeaponMechanismFactory_SO : ScriptableObject, IWeaponMechanismFactory
    {
        public abstract IWeaponMechanism CreateWeaponMechanism(Transform muzzle, IPositionProvider aimPositionProvider);
    }
}