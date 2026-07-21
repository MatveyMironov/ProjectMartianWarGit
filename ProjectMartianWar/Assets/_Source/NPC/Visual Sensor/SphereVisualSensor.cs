using System;
using System.Collections.Generic;
using UnityEngine;

namespace NPCSystem
{
    public class SphereVisualSensor
    {
        private readonly Transform _sensorTransform;
        private readonly float _senseRadius;
        private readonly LayerMask _sensedLayers;
        private readonly LayerMask _obstructionLayers;

        public SphereVisualSensor(Transform sensorTransform, float senseRadius, LayerMask sensedLayers, LayerMask obstructionLayers)
        {
            _sensorTransform = sensorTransform != null ? sensorTransform : throw new ArgumentNullException(nameof(sensorTransform));
            _senseRadius = senseRadius;
            _sensedLayers = sensedLayers;
            _obstructionLayers = obstructionLayers;
        }

        public Collider[] Sense()
        {
            Vector3 sensorPosition = _sensorTransform.position;
            Collider[] overlapColliders = Physics.OverlapSphere(sensorPosition, _senseRadius, _sensedLayers);
            List<Collider> sensedColliders = new();
            foreach (Collider collider in overlapColliders)
            {
                Vector3 colliderPosition = collider.ClosestPoint(sensorPosition);
                Vector3 directionToCollider = colliderPosition - sensorPosition;
                float distanceToCollider = directionToCollider.magnitude;
                if (Physics.Raycast(sensorPosition, directionToCollider, out RaycastHit hit, distanceToCollider, _obstructionLayers))
                {
                    if (hit.collider != collider)
                    {
                        continue;
                    }
                }

                sensedColliders.Add(collider);
            }

            return sensedColliders.ToArray();
        }
    }
}