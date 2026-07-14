using System;
using UnityEngine;

namespace WeaponSystem.Shot.Implementations.Composite
{
    public class CompositeShot : IShot
    {
        private readonly IShot[] _parts;

        public CompositeShot(IShot[] parts)
        {
            _parts = parts ?? throw new ArgumentNullException(nameof(parts));

            foreach (var part in parts)
            {
                if (part == null) throw new ArgumentNullException(nameof(part));
            }
        }

        public void Shoot(Vector3 shotPosition, Vector3 shotDirection)
        {
            foreach (var part in _parts)
            {
                part.Shoot(shotPosition, shotDirection);
            }
        }
    }
}