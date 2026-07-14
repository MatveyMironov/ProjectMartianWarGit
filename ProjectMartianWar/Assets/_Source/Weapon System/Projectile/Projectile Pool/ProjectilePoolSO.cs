using UnityEngine;
using WeaponSystem.Projectile;

namespace WeaponSystem
{
    [CreateAssetMenu(fileName = "New Projectile Pool", menuName = "Weapon System/Projectile/Pool")]
    public class ProjectilePoolSO : ScriptableObject, IProjectilePool
    {
        [SerializeField] private ProjectileMB projectilePrefab;
        [SerializeField] private int initialSize;
        [SerializeField] private int extensionSize;
        [SerializeField] private int maxSize;

        private IProjectilePool _projectilePool;
        private IProjectilePool ProjectilePool
        {
            get
            {
                if (_projectilePool == null)
                {
                    GameObject projectilesParent = new("Projectiles");
                    DontDestroyOnLoad(projectilesParent);
                    _projectilePool = new ProjectilePool(projectilePrefab,
                                                         projectilesParent.transform,
                                                         initialSize,
                                                         extensionSize,
                                                         maxSize);
                }

                return _projectilePool;
            }
        }

        public bool TryGetObject(out ProjectileMB projectile)
        {
            return ProjectilePool.TryGetObject(out projectile);
        }
    }
}