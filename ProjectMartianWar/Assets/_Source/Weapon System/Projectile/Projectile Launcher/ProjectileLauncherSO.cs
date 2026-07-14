using UnityEngine;

namespace WeaponSystem.Projectile
{
    [CreateAssetMenu(fileName = "New Projectile Launcher", menuName = "Weapon System/Projectile/Launcher")]
    public class ProjectileLauncherSO : ScriptableObject, IProjectileLauncher
    {
        [SerializeField] private ProjectilePoolSO projectilePool;
        [SerializeField] private float projectileSpeed;
        [SerializeField] private LayerMask projectileHitableLayers;
        [SerializeField] private float projectileDeathDelay;
        [SerializeField] private TrailRendererConfiguration trailRendererConfiguration;
        [SerializeField] private float projectileStopDelay;
        [SerializeField] private int damagePoints;

        private IProjectileLauncher _instance;
        public IProjectileLauncher Instance
        {
            get
            {
                if (_instance == null)
                {
                    PoolProjectileSpawner projectileSpawner = new(projectilePool);
                    _instance = new ProjectileLauncher(projectileSpawner,
                                                       projectileSpeed,
                                                       projectileHitableLayers,
                                                       projectileDeathDelay,
                                                       trailRendererConfiguration,
                                                       damagePoints,
                                                       projectileStopDelay);
                }

                return _instance;
            }
        }

        public bool TryLaunchProjectile(Vector3 launchPosition, Vector3 launchDirection, out ProjectileMB projectile)
        {
            return Instance.TryLaunchProjectile(launchPosition, launchDirection, out projectile);
        }
    }
}