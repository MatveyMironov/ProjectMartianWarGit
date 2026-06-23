using System;
using System.Collections;
using UnityEngine;
using WeaponSystem.Shot;

namespace WeaponSystem.WeaponMechanism.Implementations.Elisium
{
    public class ElisiumTimedExposive
    {
        private readonly ProjectileMB _projectile;
        private readonly IShot _shot;

        public ElisiumTimedExposive(ProjectileMB projectile,
                                    float explosionDelay,
                                    ICoroutineManager coroutineManager,
                                    IShot shot)
        {
            _projectile = projectile != null ? projectile : throw new ArgumentNullException(nameof(projectile));
            _shot = shot ?? throw new ArgumentNullException(nameof(shot));

            if (coroutineManager is null)
            {
                throw new ArgumentNullException(nameof(coroutineManager));
            }

            projectile.OnDeath += AbortTimer;
            _explodingAfterDelay = coroutineManager.StartCoroutine(ExplodingAfterDelay(explosionDelay));

            void AbortTimer()
            {
                projectile.OnDeath -= AbortTimer;
                coroutineManager.StopCoroutine(_explodingAfterDelay);
            }

        }

        private Coroutine _explodingAfterDelay;

        private IEnumerator ExplodingAfterDelay(float explosionDelay)
        {
            yield return new WaitForSeconds(explosionDelay);
            Vector3 explosionPosition = _projectile.transform.position;
            Vector3 explosionDirection = _projectile.transform.forward;
            _shot.Shoot(explosionPosition, explosionDirection);
        }
    }
}