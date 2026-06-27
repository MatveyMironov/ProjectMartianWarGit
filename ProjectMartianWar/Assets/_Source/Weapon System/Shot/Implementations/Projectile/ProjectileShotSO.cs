using UnityEngine;
using WeaponSystem.Projectile;

namespace WeaponSystem.Shot.Implementations.Projectile
{
    [CreateAssetMenu(fileName = "New Projectile Shot", menuName = "Weapon System/Shot/Projectile")]
    public class ProjectileShotSO : AShotSO
    {
        [SerializeField] private ProjectileLauncherSO projectileLauncher;

        protected override IShot CreateShot()
        {
            return new ProjectileShot(projectileLauncher);
        }
    }
}