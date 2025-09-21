using PositionProvider;
using UnityEngine;

namespace WeaponSystem.WeaponMechanism.WeaponMechanismFactory
{
    public interface IWeaponMechanismFactory
    {
        public IWeaponMechanism CreateWeaponMechanism(Transform muzzle, APositionProvider_MB aimPositionProvider);
    }
}
