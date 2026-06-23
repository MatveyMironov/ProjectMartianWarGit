using System;
using System.Collections;
using UnityEngine;

namespace WeaponSystem.Shooter.Implementations.Barrage
{
    public class BarrageShooter : IShooter
    {
        private readonly IShooter[] _shooters;
        private readonly float _shotDelay;

        private readonly MonoBehaviour _coroutineBehaviour;

        public BarrageShooter(IShooter[] shooters, float shotDelay, MonoBehaviour coroutineBehaviour)
        {
            _shooters = shooters ?? throw new ArgumentNullException(nameof(shooters));
            _shotDelay = shotDelay;
            _coroutineBehaviour = coroutineBehaviour != null ? coroutineBehaviour : throw new ArgumentNullException(nameof(coroutineBehaviour));
        }

        public void Shoot()
        {
            _coroutineBehaviour.StartCoroutine(ShootingBarrage());
        }

        private IEnumerator ShootingBarrage()
        {
            WaitForSeconds waitForShotDelay = new(_shotDelay);
            for (int i = 0; i < _shooters.Length; i++)
            {
                _shooters[i].Shoot();
                yield return waitForShotDelay;
            }
        }
    }
}