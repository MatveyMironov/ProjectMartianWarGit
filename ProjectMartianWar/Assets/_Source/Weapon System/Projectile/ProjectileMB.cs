using System;
using System.Collections;
using UnityEngine;

namespace WeaponSystem
{
    public class ProjectileMB : MonoBehaviour
    {
        [SerializeField] private TrailRenderer trailRenderer;

        private float _speed;
        private int _hitableLayers;
        private float _deathDelay;
        private HitData _hitData;
        private float _stopDelay;

        public event Action OnDeath;

        private bool _isActive;

        private Coroutine _stoppingAfterDelay;

        private void Awake()
        {
            gameObject.SetActive(false);
        }

        private void Update()
        {
            if (!_isActive) { return; }

            float distance = _speed * Time.deltaTime;

            if (TryHit(transform.position,
                       transform.forward,
                       distance,
                       _hitableLayers,
                       _hitData,
                       out Vector3 hitPosition,
                       out Vector3 hitNormal))
            {
                transform.position = hitPosition;
                KillProjectile();
            }

            transform.position = hitPosition;

            bool TryHit(Vector3 shotPosition,
                        Vector3 shotDirection,
                        float shotDistance,
                        int hitableLayers,
                        HitData hitData,
                        out Vector3 hitPosition,
                        out Vector3 hitNormal)
            {
                return RaycastHitter.TryHit(shotPosition, shotDirection, shotDistance, hitableLayers, hitData, out hitPosition, out hitNormal);
            }
        }

        public void Setup(float speed,
                          int hitableLayers,
                          float deathDelay,
                          HitData hitData,
                          TrailRendererConfiguration trailRendererConfiguration,
                          float stopDelay)
        {
            _speed = speed;
            _hitableLayers = hitableLayers;
            _deathDelay = deathDelay;
            _hitData = hitData;
            ConfigureTrailRenderer(trailRendererConfiguration);
            _stopDelay = stopDelay;
            gameObject.SetActive(true);
            _isActive = true;
            _stoppingAfterDelay = StartCoroutine(StoppingAfterDelay());

            void ConfigureTrailRenderer(TrailRendererConfiguration configuration)
            {
                if (!configuration.IsTrailRendererEnabled)
                {
                    trailRenderer.enabled = false;
                    return;
                }

                trailRenderer.enabled = true;
                trailRenderer.widthCurve = trailRendererConfiguration.WidthCurve;
                trailRenderer.time = trailRendererConfiguration.FadingTime;
                trailRenderer.material = trailRendererConfiguration.Material;
            }
        }

        private void KillProjectile()
        {
            StopCoroutine(_stoppingAfterDelay);
            StartCoroutine(DyingAfterDelay());
        }

        private IEnumerator DyingAfterDelay()
        {
            _isActive = false;
            yield return new WaitForSeconds(_deathDelay);
            gameObject.SetActive(false);
            OnDeath?.Invoke();
        }

        private IEnumerator StoppingAfterDelay()
        {
            yield return new WaitForSeconds(_stopDelay);
            KillProjectile();
        }
    }

    [Serializable]
    public struct TrailRendererConfiguration
    {
        public bool IsTrailRendererEnabled;
        public AnimationCurve WidthCurve;
        public float FadingTime;
        public Material Material;
    }
}