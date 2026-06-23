using UnityEngine;

namespace WeaponSystem.Shot.Implementations.Projectile
{
    [CreateAssetMenu(fileName = "New Projectile Shot", menuName = "Weapon System/Shot/Projectile")]
    public class ProjectileShotSO : AShotSO
    {
        [SerializeField] private ProjectilePoolSO projectilePool;
        [SerializeField] private float projectileSpeed;
        [SerializeField] private LayerMask projectileHitableLayers;
        [SerializeField] private float projectileDeathDelay;
        [SerializeField] private TrailRendererConfiguration trailRendererConfiguration;
        [SerializeField] private float projectileStopDelay;

        [SerializeField] private int damagePoints;

        protected override IShot CreateShot()
        {
            PoolProjectileSpawner projectileSpawner = new(projectilePool);
            return new ProjectileShot(
                projectileSpawner,
                projectileSpeed,
                projectileHitableLayers,
                projectileDeathDelay,
                trailRendererConfiguration,
                damagePoints,
                projectileStopDelay);
        }
    }
}