using UnityEngine;

namespace WeaponSystem.Shooter.Implementations.AudioDecorator
{
    [CreateAssetMenu(fileName = "New Shooter Audio Decorator", menuName = "Weapon System/Shooter Factory/Audio Decorator")]
    public class ShooterAudioDecoratorFactorySO : AShooterFactorySO
    {
        [SerializeField] private AShooterFactorySO actualShooterFactory;
        [SerializeField] private AudioSource sourcePrefab;
        [SerializeField] private AudioClip[] clips;

        public override IShooter CreateShooter(Transform muzzle)
        {
            IShooter actualShooter = actualShooterFactory.CreateShooter(muzzle);
            AudioSource source = Instantiate(sourcePrefab, muzzle);
            return new ShooterAudioDecorator(actualShooter, source, clips);
        }
    }
}