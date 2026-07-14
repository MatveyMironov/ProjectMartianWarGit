using System;
using UnityEngine;
using static UnityEngine.Analytics.IAnalytic;

namespace WeaponSystem.Projectile
{
    public class ProjectileLauncher : IProjectileLauncher
    {
        private readonly IProjectileSpawner _projectileSpawner;
        private readonly float _projectileSpeed;
        private readonly int _projectileHitableLayers;
        private readonly float _projectileDeathDelay;
        private readonly TrailRendererConfiguration _trailRendererConfiguration;
        private readonly float _projectileStopDelay;
        private readonly HitData _projectileHitData;

        public ProjectileLauncher(IProjectileSpawner projectileSpawner,
                                  float projectileSpeed,
                                  int projectileHitableLayers,
                                  float projectileDeathDelay,
                                  TrailRendererConfiguration trailRendererConfiguration,
                                  int damagePoints,
                                  float projectileStopDelay)
        {
            _projectileSpawner = projectileSpawner ?? throw new ArgumentNullException(nameof(projectileSpawner));
            _projectileSpeed = projectileSpeed;
            _projectileHitableLayers = projectileHitableLayers;
            _projectileDeathDelay = projectileDeathDelay;
            _trailRendererConfiguration = trailRendererConfiguration;
            _projectileStopDelay = projectileStopDelay;
            _projectileHitData = new() { damagePoints = damagePoints };
        }

        public bool TryLaunchProjectile(Vector3 launchPosition, Vector3 launchDirection, out ProjectileMB projectile)
        {
            if (_projectileSpawner.TrySpawnProjectile(out projectile))
            {
                projectile.transform.position = launchPosition;
                projectile.transform.forward = launchDirection;
                ProjectileConfiguration configuration = new(_projectileSpeed,
                                                            _projectileHitableLayers,
                                                            _projectileDeathDelay,
                                                            _projectileHitData,
                                                            _projectileStopDelay,
                                                            _trailRendererConfiguration);
                projectile.Configure(configuration);
                return true;
            }

            return false;
        }
    }
}