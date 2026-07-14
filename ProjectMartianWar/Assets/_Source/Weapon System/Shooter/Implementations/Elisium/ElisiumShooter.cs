using System;
using System.Collections;
using UnityEngine;
using WeaponSystem.Projectile;
using WeaponSystem.Shot;

namespace WeaponSystem.Shooter.Implementations.Elisium
{
    public class ElisiumShooter : IShooter
    {
        private readonly Transform _muzzle;
        private readonly IProjectileLauncher _projectileLauncher;
        private readonly IShot _explosion;
        private readonly float _explosionDistanceFromTarget;

        public ElisiumShooter(Transform muzzle,
                              IProjectileLauncher projectileLauncher,
                              IShot explosion,
                              float explosionDistanceFromTarget)
        {
            _muzzle = muzzle != null ? muzzle : throw new ArgumentNullException(nameof(muzzle));
            _projectileLauncher = projectileLauncher ?? throw new ArgumentNullException(nameof(projectileLauncher));
            _explosion = explosion ?? throw new ArgumentNullException(nameof(explosion));
            _explosionDistanceFromTarget = explosionDistanceFromTarget;
        }

        public void Shoot()
        {
            Vector3 shotPosition = _muzzle.position;
            Vector3 shotDirection = _muzzle.forward;

            if (!_projectileLauncher.TryLaunchProjectile(shotPosition, shotDirection, out ProjectileMB projectile)) { return; }

            LayerMask hitableLayers = projectile.HitableLayers;
            float projectileSpeed = projectile.Speed;
            float explosionDistanceFromTarget = _explosionDistanceFromTarget;

            if (TryGetExpectedHitPosition(shotPosition, shotDirection, out Vector3 expectedHitPosition, hitableLayers))
            {
                float explosionDelay = CalculateExplosionDelay(shotPosition,
                                                               expectedHitPosition,
                                                               projectileSpeed,
                                                               explosionDistanceFromTarget);
                CreateDelayedExplosion(projectile, explosionDelay, CoroutineManagerSingleton.Instance, _explosion);
            }
            
            bool TryGetExpectedHitPosition(Vector3 shotPosition, Vector3 ShotDirection, out Vector3 expectedHitPosition, LayerMask hitableLayers)
            {
                if (Physics.Raycast(shotPosition, shotDirection, out RaycastHit hit))
                {
                    expectedHitPosition = hit.point;
                    return true;
                }

                expectedHitPosition = Vector3.zero;
                return false;
            }

            static float CalculateExplosionDelay(Vector3 shotPosition, Vector3 expectedHitPosition, float projectileSpeed, float distanceFromTarget)
            {
                Vector3 offsetDirection = shotPosition - expectedHitPosition;
                Vector3 explosionRelativePosition = offsetDirection.normalized * distanceFromTarget;
                Vector3 explosionPosition = expectedHitPosition + explosionRelativePosition;
                Vector3 projectilePath = explosionPosition - shotPosition;
                float projectilePathLength = projectilePath.magnitude;
                return projectilePathLength / projectileSpeed;
            }

            // TODO: deal with this ugliness
            void CreateDelayedExplosion(ProjectileMB projectile,
                                        float explosionDelay,
                                        ICoroutineManager coroutineManager,
                                        IShot explosion)
            {
                Coroutine explodingAfterDelay = null;
                explodingAfterDelay = coroutineManager.StartCoroutine(ExplodingAfterDelay());
                projectile.OnObjectDisabled += AbortExplodingAfterDelay;

                IEnumerator ExplodingAfterDelay()
                {
                    yield return new WaitForSeconds(explosionDelay);

                    UnsubscribeFromProjectileDeath();

                    projectile.Stop();

                    Vector3 explosionPosition = projectile.transform.position;
                    Vector3 explosionDirection = projectile.transform.forward;
                    explosion.Shoot(explosionPosition, explosionDirection);
                }

                void AbortExplodingAfterDelay(ProjectileMB projectile)
                {
                    UnsubscribeFromProjectileDeath();

                    if (explodingAfterDelay == null) { return; }
                    coroutineManager.StopCoroutine(explodingAfterDelay);
                }

                void UnsubscribeFromProjectileDeath()
                {
                    projectile.OnObjectDisabled -= AbortExplodingAfterDelay;
                }
            }
        }
    }
}