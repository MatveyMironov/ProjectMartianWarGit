using CinemachineShakeSystem;
using UnityEngine;

namespace WeaponSystem.Shooter.Implementations.ShakingDecorator
{
    [CreateAssetMenu(fileName = "New Shooter Shaking Decorator", menuName = "Weapon System/Shooter Factory/Shaking Decorator")]
    public class ShooterShakingDecoratorFactorySO : AShooterFactorySO
    {
        [SerializeField] private AShooterFactorySO shooterFactory;

        [Space]
        [SerializeField] private float shakeAmplitude;
        [SerializeField] private float shakeFrequency;
        [SerializeField] private float shakeFadingDelay;

        public override IShooter CreateShooter(Transform muzzle)
        {
            IShooter shooter = shooterFactory.CreateShooter(muzzle);
            CinemachineCameraShakeMB shaker = CinemachineCameraShakeMB.Instance;
            return new ShooterShakingDecorator(shooter, shaker, shakeAmplitude, shakeFrequency, shakeFadingDelay);
        }
    }
}