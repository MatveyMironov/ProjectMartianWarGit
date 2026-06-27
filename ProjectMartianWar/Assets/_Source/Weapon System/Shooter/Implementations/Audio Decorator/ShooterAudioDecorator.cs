using System;
using UnityEngine;

namespace WeaponSystem.Shooter.Implementations.AudioDecorator
{
    public class ShooterAudioDecorator : IShooter
    {
        private readonly IShooter _actualShooter;
        private readonly AudioSource _source;
        private readonly AudioClip[] _clips;

        public ShooterAudioDecorator(IShooter actualShooter, AudioSource source, AudioClip[] clips)
        {
            _actualShooter = actualShooter ?? throw new ArgumentNullException(nameof(actualShooter));
            _source = source != null ? source : throw new ArgumentNullException(nameof(source));
            _clips = clips ?? throw new ArgumentNullException(nameof(clips));
        }

        public void Shoot()
        {
            AudioClip clip = SelectClip();
            _source.PlayOneShot(clip);
            _actualShooter.Shoot();

            AudioClip SelectClip()
            {
                int index = UnityEngine.Random.Range(0, _clips.Length);
                return _clips[index];
            }
        }
    }
}