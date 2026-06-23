using PositionProvider;
using System;
using UnityEngine;
using WeaponSystem.Shot;

namespace WeaponSystem.Shooter.Implementations.Simple
{
    public class SimpleShooter : IShooter
    {
        private readonly IShot _shot;
        private readonly Transform _muzzle;
        private readonly IPositionProvider _aimPositionProvider;

        public SimpleShooter(IShot shot,
                             Transform muzzle,
                             IPositionProvider aimPositionProvider)
        {
            _shot = shot ?? throw new ArgumentNullException(nameof(shot));
            _muzzle = muzzle != null ? muzzle : throw new ArgumentNullException(nameof(muzzle));
            _aimPositionProvider = aimPositionProvider ?? throw new ArgumentNullException(nameof(aimPositionProvider));
        }

        public void Shoot()
        {
            Vector3 shotPosition = _muzzle.position;
            Vector3 shotDirection = (_aimPositionProvider.Position - shotPosition).normalized;
            _shot.Shoot(shotPosition, shotDirection);
        }
    }
}