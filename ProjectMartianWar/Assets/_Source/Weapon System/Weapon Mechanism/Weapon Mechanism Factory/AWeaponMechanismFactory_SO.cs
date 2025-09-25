using PositionProvider;
using ProjectileSystem.ProjectilePool;
using UnityEngine;

namespace WeaponSystem.WeaponMechanism.WeaponMechanismFactory
{
    public abstract class AWeaponMechanismFactory_SO : ScriptableObject, IWeaponMechanismFactory
    {
        public abstract IWeaponMechanism CreateWeaponMechanism(ProjectilePool_MB projectilePool, Transform muzzle, APositionProvider_MB aimPositionProvider);
    }
}
