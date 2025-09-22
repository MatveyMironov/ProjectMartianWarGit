using ProjectileSystem.Implementations;
using UnityEngine;

namespace DemoTargetSystem
{
    public class DemoProjectile_MB : Projectile_MB
    {
        [Space]
        [SerializeField] private int damage;

        protected override void OnHit(RaycastHit hit)
        {
            base.OnHit(hit);

            if (hit.collider != null)
            {
                if (hit.collider.TryGetComponent(out DemoTarget_MB demoTarget))
                {
                    demoTarget.ReceiveDamage(damage);
                }
            }
        }
    }
}