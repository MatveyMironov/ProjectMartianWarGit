using System;
using UnityEngine;

namespace WeaponSystem.Shot.Implementations.Decorated
{
    public abstract class AShotDecorator : IShot
    {
        private readonly IShot _decoratedShot;

        protected AShotDecorator(IShot decoratedShot)
        {
            _decoratedShot = decoratedShot ?? throw new ArgumentNullException(nameof(decoratedShot));
        }

        public virtual void Shoot(Vector3 shotPosition, Vector3 shotDirection)
        {
            _decoratedShot.Shoot(shotPosition, shotDirection);
        }
    }
}