using CinemachineShakeSystem;
using System;

namespace WeaponSystem.Shooter.Implementations.ShakingDecorator
{
    public class ShooterShakingDecorator : IShooter
    {
        private readonly IShooter _shooter;

        private readonly CinemachineCameraShakeMB _shaker;
        private readonly float _shakeAmplitude;
        private readonly float _shakeFrequency;
        private readonly float _shakeFadingDelay;

        public ShooterShakingDecorator(IShooter shooter,
                                       CinemachineCameraShakeMB shaker,
                                       float shakeAmplitude,
                                       float shakeFrequency,
                                       float shakeFadingDelay)
        {
            _shooter = shooter ?? throw new ArgumentNullException(nameof(shooter));
            _shaker = shaker != null ? shaker : throw new ArgumentNullException(nameof(shaker));
            _shakeAmplitude = shakeAmplitude;
            _shakeFrequency = shakeFrequency;
            _shakeFadingDelay = shakeFadingDelay;
        }

        public void Shoot()
        {
            _shooter.Shoot();
            _shaker.ShakeCamera(_shakeAmplitude, _shakeFadingDelay);
        }
    }
}