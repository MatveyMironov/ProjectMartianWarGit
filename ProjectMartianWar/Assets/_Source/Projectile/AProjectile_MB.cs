using UnityEditor;
using UnityEngine;

namespace ProjectileSystem
{
    public abstract class AProjectile_MB : MonoBehaviour
    {
        protected abstract Vector3 AppliedVelocity { get; }
        protected abstract LayerMask HitableLayers { get; }

        private void Update()
        {
            // Calculate next position
            Vector3 nextPosition = transform.position + AppliedVelocity * Time.deltaTime;

            // Check if projectile collided with something
            if (Physics.Linecast(transform.position, nextPosition, out RaycastHit hit, HitableLayers))
            {
                transform.position = hit.point;
                OnHit();
            }
            else
            {
                transform.position = nextPosition;
            }

            OnUpdate();
        }

        protected abstract void OnUpdate();

        protected abstract void OnHit();
    }
}