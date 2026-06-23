using System;
using UnityEngine;

namespace WeaponSystem.Shot.Implementations.Projectile
{
    public class ProjectileShot : IShot
    {
        private readonly IProjectileSpawner _projectileSpawner;
        private readonly float _projectileSpeed;
        private readonly int _projectileHitableLayers;
        private readonly float _projectileDeathDelay;
        private readonly int _damagePoints;
        private readonly TrailRendererConfiguration _trailRendererConfiguration;
        private readonly float _stopDelay;

        public ProjectileShot(IProjectileSpawner projectileSpawner,
                              float projectileSpeed,
                              int projectileHitableLayers,
                              float projectileDeathDelay,
                              TrailRendererConfiguration trailRendererConfiguration,
                              int damagePoints,
                              float stopDelay)
        {
            _projectileSpawner = projectileSpawner ?? throw new ArgumentNullException(nameof(projectileSpawner));
            _projectileSpeed = projectileSpeed;
            _projectileHitableLayers = projectileHitableLayers;
            _projectileDeathDelay = projectileDeathDelay;
            _trailRendererConfiguration = trailRendererConfiguration;
            _damagePoints = damagePoints;
            _stopDelay = stopDelay;
        }

        public void Shoot(Vector3 shotPosition, Vector3 shotDirection)
        {
            HitData hitData = new() { damagePoints = _damagePoints };

            ProjectileMB projectile = _projectileSpawner.SpawnProjectile();
            projectile.transform.position = shotPosition;
            projectile.transform.forward = shotDirection;
            projectile.Setup(_projectileSpeed,
                             _projectileHitableLayers,
                             _projectileDeathDelay,
                             hitData,
                             _trailRendererConfiguration,
                             _stopDelay);
        }
    }
}