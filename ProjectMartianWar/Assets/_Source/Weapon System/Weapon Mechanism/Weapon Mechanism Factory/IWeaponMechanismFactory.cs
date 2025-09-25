using PositionProvider;
using ProjectileSystem.ProjectilePool;
using UnityEngine;

namespace WeaponSystem.WeaponMechanism.WeaponMechanismFactory
{
    public interface IWeaponMechanismFactory
    {
        public IWeaponMechanism CreateWeaponMechanism(ProjectilePool_MB projectilePool, Transform muzzle, APositionProvider_MB aimPositionProvider);
    }
}
