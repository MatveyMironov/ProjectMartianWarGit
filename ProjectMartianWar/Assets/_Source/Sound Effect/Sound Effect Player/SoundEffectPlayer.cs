using System;
using UnityEngine;

namespace SoundEffectSystem
{
    public class SoundEffectPlayer : ISoundEffectPlayer
    {
        private readonly ISoundPlayerPool _soundEffectPool;

        public SoundEffectPlayer(ISoundPlayerPool soundEffectPool)
        {
            _soundEffectPool = soundEffectPool ?? throw new ArgumentNullException(nameof(soundEffectPool));
        }

        public void PlaySoundEffect(AudioClip sound, Vector3 position)
        {
            SoundEffectMB soundEffect = _soundEffectPool.GetSoundPlayer();
            soundEffect.transform.position = position;
            soundEffect.Play(sound);
        }
    }
}