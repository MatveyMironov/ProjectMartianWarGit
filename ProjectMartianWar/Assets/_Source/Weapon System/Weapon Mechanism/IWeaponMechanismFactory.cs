using PositionProvider;
using UnityEngine;

namespace WeaponSystem.WeaponMechanism
{
    public interface IWeaponMechanismFactory
    {
        public IWeaponMechanism CreateWeaponMechanism(Transform muzzle, IPositionProvider aimPositionProvider);
    }
}