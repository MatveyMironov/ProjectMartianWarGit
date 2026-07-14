using SoundPlayerSystem;
using System;
using UnityEngine;

namespace WeaponSystem.Shot.Implementations.Sound
{
    public class SoundShot : IShot
    {
        private readonly ISoundPlayer _soundEffectPlayer;
        private readonly AudioClip _sound;

        public SoundShot(ISoundPlayer soundEffectPlayer, AudioClip sound)
        {
            _soundEffectPlayer = soundEffectPlayer ?? throw new ArgumentNullException(nameof(soundEffectPlayer));
            _sound = sound != null ? sound : throw new ArgumentNullException(nameof(sound));
        }

        public void Shoot(Vector3 shotPosition, Vector3 shotDirection)
        {
            _soundEffectPlayer.PlaySound(_sound, shotPosition);
        }
    }
}