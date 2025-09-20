using System;
using UnityEngine;

namespace WeaponSystem.Shooter.Implementations
{
    public class CompositeShooter : IShooter
    {
        private readonly IShooter[] _shooters;

        public CompositeShooter(IShooter[] shooters)
        {
            _shooters = shooters ?? throw new ArgumentNullException(nameof(shooters));
        }

        public void Shoot(Vector3 muzzlePosition, Quaternion muzzleRotation)
        {
            foreach (var shooter in _shooters)
            {
                shooter.Shoot(muzzlePosition, muzzleRotation);
            }
        }
    }
}
