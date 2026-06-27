using UnityEngine;
using WeaponSystem.Projectile;

namespace WeaponSystem
{
    [CreateAssetMenu(fileName = "New Projectile Pool", menuName = "Weapon System/Projectile/Pool")]
    public class ProjectilePoolSO : ScriptableObject, IProjectilePool
    {
        [SerializeField] private ProjectileMB projectilePrefab;
        [SerializeField] private int initialSize;
        [SerializeField] private int increaseSize;

        private ProjectilePool _projectilePool;
        private ProjectilePool ProjectilePool
        {
            get
            {
                if (_projectilePool == null)
                {
                    GameObject projectilesParent = new("Projectiles");
                    DontDestroyOnLoad(projectilesParent);
                    _projectilePool = new(projectilePrefab,
                                          projectilesParent.transform,
                                          initialSize,
                                          increaseSize);
                }

                return _projectilePool;
            }
        }

        public ProjectileMB GetProjectile()
        {
            return ProjectilePool.GetProjectile();
        }

        public void ReleaseProjectile(ProjectileMB projectile)
        {
            ProjectilePool.ReleaseProjectile(projectile);
        }
    }
}