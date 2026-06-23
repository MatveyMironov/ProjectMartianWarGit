using System;
using UnityEngine;

namespace WeaponSystem.Shot.Implementations.Ring
{
    public class RingShot : IShot
    {
        private readonly IShot[] _shots;

        private readonly float _sectorRotationAngleOffset;
        private readonly float _sectorShotPositionOffset;
        private readonly float _scatterAngle;

        public RingShot(IShot[] shots, float sectorRotationAngleOffset, float sectorShotPositionOffset, float scatterAngle)
        {
            _shots = shots ?? throw new ArgumentNullException(nameof(shots));
            _sectorRotationAngleOffset = sectorRotationAngleOffset;
            _sectorShotPositionOffset = sectorShotPositionOffset;
            _scatterAngle = scatterAngle;
        }

        public void Shoot(Vector3 shotPosition, Vector3 shotDirection)
        {
            float rotationAngleIteration = 360.0f / _shots.Length;
            float scatterAngleRad = _scatterAngle * Mathf.Deg2Rad;
            for (int i = 0; i < _shots.Length; i++)
            {
                float sectorRotationAngle = i * rotationAngleIteration + _sectorRotationAngleOffset;

                Quaternion sectorRotation = Quaternion.AngleAxis(sectorRotationAngle, shotDirection);
                Vector3 sectorDirection = sectorRotation * Vector3.up;
                Vector3 sectorShotRelativePosition = sectorDirection * _sectorShotPositionOffset;
                Vector3 sectorShotPosition = shotPosition + sectorShotRelativePosition;

                Vector3 sectorShotDirection = Vector3.RotateTowards(shotDirection, sectorDirection, scatterAngleRad, 0.0f);

                _shots[i].Shoot(sectorShotPosition, sectorShotDirection);
            }
        }
    }
}