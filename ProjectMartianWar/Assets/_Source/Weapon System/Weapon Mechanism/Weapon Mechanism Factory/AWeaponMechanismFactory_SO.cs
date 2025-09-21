using PositionProvider;
using UnityEngine;

namespace WeaponSystem.WeaponMechanism.WeaponMechanismFactory
{
    public abstract class AWeaponMechanismFactory_SO : ScriptableObject, IWeaponMechanismFactory
    {
        public abstract IWeaponMechanism CreateWeaponMechanism(Transform muzzle, APositionProvider_MB aimPositionProvider);
    }
}
