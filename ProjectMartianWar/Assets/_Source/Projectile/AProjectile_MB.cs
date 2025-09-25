using ObjectPoolSystem;
using ProjectileSystem.Implementations;
using System;
using UnityEngine;

namespace ProjectileSystem
{
    public abstract class AProjectile_MB : MonoBehaviour, IPoolable<AProjectile_MB>
    {
        protected abstract Vector3 AppliedVelocity { get; }
        protected abstract LayerMask HitableLayers { get; }

        public event Action<AProjectile_MB> OnObjectDisabled;

        protected virtual void Update()
        {
            // Calculate next position
            Vector3 nextPosition = transform.position + AppliedVelocity * Time.deltaTime;

            // Check if projectile collided with something
            if (Physics.Linecast(transform.position, nextPosition, out RaycastHit hit, HitableLayers))
            {
                transform.position = hit.point;
                OnHit(hit);
            }
            else
            {
                transform.position = nextPosition;
            }
        }

        private void OnDisable()
        {
            OnObjectDisabled?.Invoke(this);
        }

        protected abstract void OnHit(RaycastHit hit);
    }
}