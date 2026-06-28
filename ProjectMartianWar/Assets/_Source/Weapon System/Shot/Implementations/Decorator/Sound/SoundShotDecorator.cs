using SoundEffectSystem;
using System;
using UnityEngine;

namespace WeaponSystem.Shot.Implementations.Decorated.Implementations
{
    public class SoundShotDecorator : AShotDecorator
    {
        private readonly ISoundEffectPlayer _soundEffectPlayer;
        private readonly AudioClip _sound;

        public SoundShotDecorator(IShot decoratedShot,
                                  ISoundEffectPlayer soundEffectPlayer,
                                  AudioClip sound) : base(decoratedShot)
        {
            _soundEffectPlayer = soundEffectPlayer ?? throw new ArgumentNullException(nameof(soundEffectPlayer));
            _sound = sound != null ? sound : throw new ArgumentNullException(nameof(sound));
        }

        public override void Shoot(Vector3 shotPosition, Vector3 shotDirection)
        {
            base.Shoot(shotPosition, shotDirection);
            PlaySound(shotPosition);

            void PlaySound(Vector3 position)
            {
                _soundEffectPlayer.PlaySoundEffect(_sound, position);
            }
        }
    }
}