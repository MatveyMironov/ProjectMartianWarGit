using DemoTargetSystem;
using ObjectPoolSystem;
using System;
using System.Collections;
using UnityEngine;

namespace ProjectileSystem
{
    [RequireComponent(typeof(TrailRenderer))]
    public class Projectile_MB : MonoBehaviour, IPoolable<Projectile_MB>
    {
        [SerializeField] private LayerMask hitableLayers;

        private TrailRenderer _trailRenderer;

        private ProjectileConfiguration _projectileData;

        private float _downwardSpeed;
        private float _lifeTime;
        private Coroutine _disablingAfterDelay;
        private bool _isActive;

        public event Action<Projectile_MB> OnObjectDisabled;

        private void Awake()
        {
            _trailRenderer = GetComponent<TrailRenderer>();
        }

        protected virtual void Update()
        {
            if (!_isActive)
                return;

            if (_projectileData.GravitationalAcceleration != 0)
                _downwardSpeed += _projectileData.GravitationalAcceleration * Time.deltaTime;
            Vector3 AppliedVelocity = (transform.forward * _projectileData.ForwardSpeed) + (Vector3.down * _downwardSpeed);
            Vector3 nextPosition = transform.position + (AppliedVelocity * Time.deltaTime);
            if (Physics.Linecast(transform.position, nextPosition, out RaycastHit hit, hitableLayers))
            {
                transform.position = hit.point;
                OnHit(hit);
            }
            else
            {
                transform.position = nextPosition;
            }

            // Count down to death
            _lifeTime += Time.deltaTime;
            if (_lifeTime >= _projectileData.DeathTime)
            {
                Disable();
            }
        }

        public void Setup(ProjectileConfiguration projectileConfiguration)
        {
            _projectileData = projectileConfiguration;
            _lifeTime = 0.0f;
            _isActive = true;
            SetupTrailRenderer(projectileConfiguration.ProjectileTrailRendererConfiguration);
            gameObject.SetActive(true);

            void SetupTrailRenderer(ProjectileConfiguration.TrailRendererConfiguration trailRendererConfiguration)
            {
                _trailRenderer.widthCurve = trailRendererConfiguration.WidthCurve;
                _trailRenderer.time = trailRendererConfiguration.Time;
                _trailRenderer.colorGradient = trailRendererConfiguration.ColorGradient;
                _trailRenderer.materials = trailRendererConfiguration.Materials;
            }
        }

        private void OnHit(RaycastHit hit)
        {
            // Deal damage
            if (hit.collider != null)
            {
                if (hit.collider.TryGetComponent(out DemoTarget_MB demoTarget))
                {
                    demoTarget.ReceiveDamage(_projectileData.Damage);
                }
            }

            // Create hit effect
            Instantiate(_projectileData.HitEffectObject, hit.point + transform.forward * -0.01f, Quaternion.identity);

            // Disable object after delay
            DisableWithDelay();
        }

        private void Disable()
        {
            _isActive = false;
            gameObject.SetActive(false);
        }

        private void DisableWithDelay()
        {
            _disablingAfterDelay = StartCoroutine(DisablingAfterDelay());
        }

        private IEnumerator DisablingAfterDelay()
        {
            _isActive = false;

            yield return new WaitForSeconds(_projectileData.DisableDelay);

            gameObject.SetActive(false);
        }

        protected virtual void OnEnable()
        {
            if (!_isActive)
                Disable();
        }

        protected virtual void OnDisable()
        {
            if (_disablingAfterDelay != null)
                StopCoroutine(_disablingAfterDelay);
            OnObjectDisabled?.Invoke(this);
        }

        [Serializable]
        public struct ProjectileConfiguration
        {
            [SerializeField] private float forwardSpeed;
            [SerializeField] private float gravitationalAcceleration;
            [SerializeField] private float deathTime;
            [SerializeField] private int damage;
            [SerializeField] private GameObject hitEffectObject;
            [SerializeField] private float disableDelay;

            [Space]
            [SerializeField] private TrailRendererConfiguration trailRendererConfiguration;

            public readonly float ForwardSpeed { get => forwardSpeed; }
            public readonly float GravitationalAcceleration { get => gravitationalAcceleration; }
            public readonly float DeathTime { get => deathTime; }
            public readonly int Damage { get => damage; }
            public readonly GameObject HitEffectObject { get => hitEffectObject; }
            public readonly float DisableDelay { get => disableDelay; }
            public readonly TrailRendererConfiguration ProjectileTrailRendererConfiguration { get => trailRendererConfiguration; }

            [Serializable]
            public struct TrailRendererConfiguration
            {
                [SerializeField] private AnimationCurve widthCurve;
                [SerializeField] private float time;
                [SerializeField] private Gradient colorGradient;
                [SerializeField] public Material[] Materials;

                public readonly AnimationCurve WidthCurve { get => widthCurve; }
                public readonly float Time { get => time; }
                public readonly Gradient ColorGradient { get => colorGradient; }
            }
        }
    }
}