using System;
using System.Collections;
using UnityEngine;

namespace WeaponSystem.TestTarget
{
    public class TestTargetMB : MonoBehaviour, IHitable
    {
        [SerializeField] private int maxHealthPoints;
        [SerializeField] private float revivalDelay;
        [SerializeField] private Collider targetCollider;
        [SerializeField] private MeshRenderer targetMeshRenderer;

        public int MaxHealthPoints { get => maxHealthPoints; }

        public int HealthPoints { get; private set; }
        public event Action<int> OnHealthPointsChanged;

        public bool IsDead { get; private set; }
        public event Action OnDeath;
        public event Action OnRevival;

        public float RevivingTimer { get; private set; }
        public event Action<float> OnResurrectionTimerChanged;

        private void Awake()
        {
            FillHealth();
        }

        public void Hit(HitData data)
        {
            RecieveDamage(data.damagePoints);

            void RecieveDamage(int damagePoints)
            {
                HealthPoints -= damagePoints;
                OnHealthPointsChanged?.Invoke(-damagePoints);
                if (HealthPoints <= 0)
                {
                    Die();
                }
            }

            void Die()
            {
                HealthPoints = 0;
                targetCollider.enabled = false;
                targetMeshRenderer.enabled = false;
                IsDead = true;
                OnDeath?.Invoke();
                StartCoroutine(Reviving());
            }
        }

        private IEnumerator Reviving()
        {
            while (RevivingTimer < revivalDelay)
            {
                yield return null;
                RevivingTimer += Time.deltaTime;
            }
            RevivingTimer = 0.0f;
            Revive();

            void Revive()
            {
                FillHealth();
                targetCollider.enabled = true;
                targetMeshRenderer.enabled = true;
                IsDead = false;
                OnRevival?.Invoke();
            }
        }

        private void FillHealth()
        {
            HealthPoints = MaxHealthPoints;
        }
    }
}