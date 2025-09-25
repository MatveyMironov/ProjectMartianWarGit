using ProjectileSystem;
using ProjectileSystem.ProjectilePool;
using System;
using UnityEngine;

namespace WeaponSystem.Shooter.Implementations
{
    public class MultipleProjectileRingShooter : IShooter
    {
        private readonly ProjectilePool_MB _projectilePool;
        private readonly Projectile_MB.ProjectileConfiguration _projectileConfiguration;
        private readonly RingConfiguration _ringConfiguration;

        public MultipleProjectileRingShooter(ProjectilePool_MB projectilePool, Projectile_MB.ProjectileConfiguration projectileConfiguration, RingConfiguration ringConfiguration)
        {
            _projectilePool = projectilePool != null ? projectilePool : throw new ArgumentNullException(nameof(projectilePool));
            _projectileConfiguration = projectileConfiguration;
            _ringConfiguration = ringConfiguration ?? throw new ArgumentNullException(nameof(ringConfiguration));
        }

        public void Shoot(Vector3 muzzlePosition, Quaternion muzzleRotation)
        {
            float rotationAngleIteration = 360.0f / _ringConfiguration.ShotsCount;
            Vector3 muzzleRotationEuler = muzzleRotation.eulerAngles;
            for (int i = 0; i < _ringConfiguration.ShotsCount; i++)
            {
                float shotRotationAngle = i * rotationAngleIteration + _ringConfiguration.AngleOffset;
                float shotRotationAngleRad = shotRotationAngle * Mathf.Deg2Rad;
                float shotAngleX = Mathf.Cos(shotRotationAngleRad) * _ringConfiguration.ScatterAngle;
                float shotAngleY = Mathf.Sin(shotRotationAngleRad) * _ringConfiguration.ScatterAngle;
                Vector3 shotRotationEuler = muzzleRotationEuler + new Vector3(shotAngleX, shotAngleY, 0.0f);
                Quaternion shotRotation = Quaternion.Euler(shotRotationEuler);
                if (_projectilePool.TryGetObject(out var projectile))
                {
                    projectile.transform.SetPositionAndRotation(muzzlePosition, shotRotation);
                    projectile.Setup(_projectileConfiguration);
                }
            }
        }

        [Serializable]
        public class RingConfiguration
        {
            [SerializeField] private int shotsCount;
            [SerializeField] private float ringAngle;
            [SerializeField] private float angleOffset;

            public int ShotsCount { get => shotsCount; }
            public float ScatterAngle { get =>  ringAngle; }
            public float AngleOffset { get => angleOffset; }
        }
    }
}
