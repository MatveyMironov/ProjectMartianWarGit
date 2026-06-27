using System;
using UnityEngine;
using WeaponSystem.Shot;

namespace WeaponSystem.Shooter.Implementations.Simple
{
    public class SimpleShooter : IShooter
    {
        private readonly IShot _shot;
        private readonly Transform _muzzle;

        public SimpleShooter(IShot shot, Transform muzzle)
        {
            _shot = shot ?? throw new ArgumentNullException(nameof(shot));
            _muzzle = muzzle != null ? muzzle : throw new ArgumentNullException(nameof(muzzle));
        }

        public void Shoot()
        {
            Vector3 shotPosition = _muzzle.position;
            Vector3 shotDirection = _muzzle.forward;
            _shot.Shoot(shotPosition, shotDirection);
        }
    }
}