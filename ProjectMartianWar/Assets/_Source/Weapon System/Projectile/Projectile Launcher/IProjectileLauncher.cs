using UnityEngine;

namespace WeaponSystem.Projectile
{
    public interface IProjectileLauncher
    {
        bool TryLaunchProjectile(Vector3 launchPosition, Vector3 launchDirection, out ProjectileMB projectile);
    }
}