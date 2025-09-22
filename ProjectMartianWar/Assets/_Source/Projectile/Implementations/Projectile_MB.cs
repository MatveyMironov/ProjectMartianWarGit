using UnityEngine;

namespace ProjectileSystem.Implementations
{
    public class Projectile_MB : AProjectile_MB
    {
        [SerializeField] private float forwardSpeed;
        [SerializeField] private float gravitationalAcceleration;

        [Space]
        [SerializeField] private float deathTime;

        [Space]
        [SerializeField] private LayerMask hitableLayers;

        [Space]
        [SerializeField] private GameObject hitEffectObject;

        private float _lifeTime;

        private float _downwardSpeed;
        protected override Vector3 AppliedVelocity => transform.forward * forwardSpeed + Vector3.up * _downwardSpeed;
        protected override LayerMask HitableLayers => hitableLayers;

        protected override void OnUpdate()
        {
            // Count down to death
            _lifeTime += Time.deltaTime;
            if (_lifeTime >= deathTime)
            {
                Destroy(gameObject);
            }

            // Apply gravitational acceleration
            _downwardSpeed += gravitationalAcceleration * Time.deltaTime;
        }

        protected override void OnHit(RaycastHit hit)
        {
            // Create hit effect
            Instantiate(hitEffectObject, hit.point + transform.forward * -0.01f, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}