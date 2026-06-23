using System;
using UnityEngine;

namespace WeaponSystem.Shot.Implementations.Raycast
{
    public class RaycastShot : IShot
    {
        private readonly float _maxDistance;
        private readonly LayerMask _hitableLayers;
        private readonly IRaycastWeaponEffectsController _effectsController;

        private readonly int _damagePoints;

        public RaycastShot(float maxDistance,
                           LayerMask hitableLayers,
                           IRaycastWeaponEffectsController effectsController,
                           int damagePoints)
        {
            _maxDistance = maxDistance;
            _hitableLayers = hitableLayers;
            _effectsController = effectsController ?? throw new ArgumentNullException(nameof(effectsController));
            _damagePoints = damagePoints;
        }

        public void Shoot(Vector3 shotPosition, Vector3 shotDirection)
        {
            TryHit(shotPosition, shotDirection, _maxDistance, _hitableLayers, out Vector3 hitPosition, out Vector3 hitNormal);
            CreateEffects(shotPosition, shotDirection, hitPosition, hitNormal);

            bool TryHit(Vector3 shotPosition,
                        Vector3 shotDirection,
                        float shotDistance,
                        int hitableLayers,
                        out Vector3 hitPosition,
                        out Vector3 hitNormal)
            {
                HitData hitData = new() { damagePoints = _damagePoints };
                return RaycastHitter.TryHit(shotPosition, shotDirection, shotDistance, hitableLayers, hitData, out hitPosition, out hitNormal);
            }

            void CreateEffects(Vector3 shotPosition,
                               Vector3 shotDirection,
                               Vector3 hitPosition,
                               Vector3 hitNormal)
            {
                _effectsController.CreateEffect(shotPosition, shotDirection, hitPosition, hitNormal);
            }
        }
    }
}