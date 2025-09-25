using System.Collections;
using UnityEngine;

namespace ProjectileSystem.Implementations
{
    public class Projectile_MB : AProjectile_MB
    {
        [SerializeField] private float forwardSpeed;
        [SerializeField] private float gravitationalAcceleration;
        [SerializeField] private float deathTime;

        [Header("Hit")]
        [SerializeField] private LayerMask hitableLayers;
        [SerializeField] private GameObject hitEffectObject;
        [SerializeField] private float disableDelay;

        private float _lifeTime;
        private float _downwardSpeed;

        protected override Vector3 AppliedVelocity => (transform.forward * forwardSpeed) + (Vector3.up * _downwardSpeed);
        protected override LayerMask HitableLayers => hitableLayers;

        private Coroutine _waitingToDisable;

        protected override void Update()
        {
            base.Update();

            // Count down to death
            _lifeTime += Time.deltaTime;
            if (_lifeTime >= deathTime)
            {
                _lifeTime = 0.0f;
                gameObject.SetActive(false);
            }

            // Apply gravitational acceleration
            _downwardSpeed += gravitationalAcceleration * Time.deltaTime;
        }

        protected override void OnHit(RaycastHit hit)
        {
            // Create hit effect
            Instantiate(hitEffectObject, hit.point + transform.forward * -0.01f, Quaternion.identity);

            // Disable object after delay
            _waitingToDisable = StartCoroutine(WaitingToDisable());
        }

        private IEnumerator WaitingToDisable()
        {
            yield return new WaitForSeconds(disableDelay);

            _lifeTime = 0.0f;
            gameObject.SetActive(false);
        }
    }
}