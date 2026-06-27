using UnityEngine;

namespace WeaponSystem.Projectile
{
    public interface IProjectileLauncher
    {
        ProjectileMB Launch(Vector3 launchPosition, Vector3 launchDirection);
    }
}