using System;
using UnityEngine;

namespace DemoTargetSystem
{
    public class DemoTarget_MB : MonoBehaviour
    {
        [SerializeField] private int maxHealthPoints;
        [SerializeField] private float resurrectionTime;
        [SerializeField] private Collider targetCollider;
        [SerializeField] private MeshRenderer targetMeshRenderer;

        public int HealthPoints { get; private set; }
        public int MaxHealthPoints { get => maxHealthPoints; }
        public event Action<int> OnHealthPointsChanged;

        public bool IsDead { get; private set; }
        public event Action OnDeath;

        public float DeathTimer { get; private set; }
        public event Action OnResurrection;

        private void Awake()
        {
            HealthPoints = MaxHealthPoints;
        }

        private void Update()
        {
            if (IsDead)
            {
                DeathTimer += Time.deltaTime;
                if (DeathTimer >= resurrectionTime)
                {
                    DeathTimer = 0.0f;
                    Resurrect();
                }
            }
        }

        public void ReceiveDamage(int damagePoints)
        {
            HealthPoints -= damagePoints;
            OnHealthPointsChanged?.Invoke(-damagePoints);

            if (HealthPoints <= 0)
            {
                Die();
            }
        }

        private void Die()
        {
            targetCollider.enabled = false;
            targetMeshRenderer.enabled = false;
            IsDead = true;
            OnDeath?.Invoke();
        }

        private void Resurrect()
        {
            HealthPoints = MaxHealthPoints;
            targetCollider.enabled = true;
            targetMeshRenderer.enabled = true;
            IsDead = false;
            OnResurrection?.Invoke();
        }
    }
}