using System;
using UnityEngine;
using WeaponSystem.Shot;

namespace WeaponSystem.WeaponMechanism.Implementations.Elisium
{
    public class ElisiumShot : IShot
    {
        private readonly IProjectileSpawner _projectileSpawner;
        private readonly float _projectileSpeed;
        private readonly int _projectileHitableLayers;
        private readonly float _projectileDeathDelay;
        private readonly int _damagePoints;
        private readonly TrailRendererConfiguration _trailRendererConfiguration;
        private readonly float _stopDelay;

        private readonly float _explosionOffset;
        private readonly IShot _explosion;

        private Vector3 _aimPosition;

        public ElisiumShot(IProjectileSpawner projectileSpawner,
                           float projectileSpeed,
                           int projectileHitableLayers,
                           float projectileDeathDelay,
                           int damagePoints,
                           TrailRendererConfiguration trailRendererConfiguration,
                           float stopDelay,
                           float explosionOffset,
                           IShot explosion)
        {
            _projectileSpawner = projectileSpawner ?? throw new ArgumentNullException(nameof(projectileSpawner));
            _projectileSpeed = projectileSpeed;
            _projectileHitableLayers = projectileHitableLayers;
            _projectileDeathDelay = projectileDeathDelay;
            _damagePoints = damagePoints;
            _trailRendererConfiguration = trailRendererConfiguration;
            _stopDelay = stopDelay;
            _explosionOffset = explosionOffset;
            _explosion = explosion ?? throw new ArgumentNullException(nameof(explosion));
        }

        public void Shoot(Vector3 shotPosition, Vector3 shotDirection)
        {
            HitData hitData = new() { damagePoints = _damagePoints };

            ProjectileMB projectile = _projectileSpawner.SpawnProjectile();

            float explosionDelay = CalculateExplosionDelay(shotPosition, _aimPosition);
            ElisiumTimedExposive elisiumTimedExposive = new(projectile,
                                                            explosionDelay,
                                                            CoroutineManagerSingleton.Instance, 
                                                            _explosion);

            projectile.transform.position = shotPosition;
            projectile.transform.forward = shotDirection;
            projectile.Setup(_projectileSpeed,
                             _projectileHitableLayers,
                             _projectileDeathDelay,
                             hitData,
                             _trailRendererConfiguration,
                             explosionDelay);

            float CalculateExplosionDelay(Vector3 shotPosition, Vector3 aimPosition)
            {
                Vector3 offsetDirection = shotPosition - aimPosition;
                Vector3 explosionRelativePosition = offsetDirection.normalized * _explosionOffset;
                Vector3 explosionPosition = aimPosition + explosionRelativePosition;
                Vector3 projectilePath = explosionPosition - shotPosition;
                float projectilePathLength = projectilePath.magnitude;
                return projectilePathLength / _projectileSpeed;
            }
        }

        public void SetAimPosition(Vector3 aimPosition)
        {
            _aimPosition = aimPosition;
        }
    }
}