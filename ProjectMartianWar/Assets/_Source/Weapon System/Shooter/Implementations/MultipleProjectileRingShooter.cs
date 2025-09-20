using System;
using UnityEngine;

namespace WeaponSystem.Shooter.Implementations
{
    public class MultipleProjectileRingShooter : IShooter
    {
        private readonly GameObject _projectilePrefab;
        private readonly RingConfiguration _ringConfiguration;

        public MultipleProjectileRingShooter(GameObject projectilePrefab, RingConfiguration ringConfiguration)
        {
            _projectilePrefab = projectilePrefab != null ? projectilePrefab : throw new ArgumentNullException(nameof(projectilePrefab));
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
                UnityEngine.Object.Instantiate(_projectilePrefab, muzzlePosition, shotRotation);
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
