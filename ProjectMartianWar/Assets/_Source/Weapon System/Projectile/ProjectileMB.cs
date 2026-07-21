using NPCSystem;
using ObjectPoolSystem;
using System;
using System.Collections;
using UnityEngine;

namespace WeaponSystem.Projectile
{
    public class ProjectileMB : MonoBehaviour, IPoolable<ProjectileMB>
    {
        [SerializeField] private TrailRenderer trailRenderer;
        [SerializeField] private ShotAlertZoneRaycasterSO shotAlertZoneRaycaster;

        #region Configuration
        public float Speed { get; private set; }
        public int HitableLayers { get; private set; }
        public float DeathDelay { get; private set; }
        public HitData HitData { get; private set; }
        public float StopDelay { get; private set; }
        #endregion

        public event Action<ProjectileMB> OnObjectDisabled;

        private bool _isActive;
        private Coroutine _stoppingAfterDelay;

        private void Awake()
        {
            gameObject.SetActive(false);
        }

        private void Update()
        {
            if (!_isActive) { return; }

            MoveProjectile();

            #region Local Functions
            void MoveProjectile()
            {
                Vector3 startPosition = transform.position;
                Vector3 direction = transform.forward;
                float distance = Speed * Time.deltaTime;

                AlertOfProjectile(startPosition, direction, distance);

                if (TryHit(startPosition,
                       direction,
                       distance,
                       out Vector3 endPosition,
                       out _))
                {
                    Stop();
                }

                transform.position = endPosition;
            }

            void AlertOfProjectile(Vector3 startPosition, Vector3 direction, float distance)
            {
                shotAlertZoneRaycaster.RaycastShotAlertZones(startPosition, direction, distance);
            }

            bool TryHit(Vector3 shotPosition,
                        Vector3 shotDirection,
                        float shotDistance,
                        out Vector3 hitPosition,
                        out Vector3 hitNormal)
            {
                return RaycastHitter.TryHit(shotPosition,
                                            shotDirection,
                                            shotDistance,
                                            HitableLayers,
                                            HitData,
                                            out hitPosition,
                                            out hitNormal);
            }
            #endregion
        }

        private void OnDisable()
        {
            OnObjectDisabled?.Invoke(this);
        }

        public void Configure(ProjectileConfiguration configuration)
        {
            Speed = configuration.speed;
            HitableLayers = configuration.hitableLayers;
            DeathDelay = configuration.deathDelay;
            HitData = configuration.hitData;
            StopDelay = configuration.stopDelay;
            ConfigureTrailRenderer(configuration.trailRendererConfiguration);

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
                trailRenderer.widthCurve = configuration.WidthCurve;
                trailRenderer.time = configuration.FadingTime;
                trailRenderer.material = configuration.Material;
            }
        }

        public void Stop()
        {
            StopCoroutine(_stoppingAfterDelay);
            StartCoroutine(DisablingAfterDelay());
        }

        private IEnumerator DisablingAfterDelay()
        {
            _isActive = false;
            yield return new WaitForSeconds(DeathDelay);
            gameObject.SetActive(false);
        }

        private IEnumerator StoppingAfterDelay()
        {
            yield return new WaitForSeconds(StopDelay);
            Stop();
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

    [Serializable]
    public struct ProjectileConfiguration
    {
        public float speed;
        public int hitableLayers;
        public float deathDelay;
        public HitData hitData;
        public float stopDelay;
        public TrailRendererConfiguration trailRendererConfiguration;

        public ProjectileConfiguration(float speed,
                                       int hitableLayers,
                                       float deathDelay,
                                       HitData hitData,
                                       float stopDelay,
                                       TrailRendererConfiguration trailRendererConfiguration)
        {
            this.speed = speed;
            this.hitableLayers = hitableLayers;
            this.deathDelay = deathDelay;
            this.hitData = hitData;
            this.stopDelay = stopDelay;
            this.trailRendererConfiguration = trailRendererConfiguration;
        }
    }
}