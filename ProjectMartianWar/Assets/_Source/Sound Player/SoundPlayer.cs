using System;
using UnityEngine;

namespace SoundPlayerSystem
{
    public class SoundPlayer : ISoundPlayer
    {
        private readonly ISoundSourceProvider _soundSourceProvider;

        public SoundPlayer(ISoundSourceProvider soundSourceProvider)
        {
            _soundSourceProvider = soundSourceProvider ?? throw new ArgumentNullException(nameof(soundSourceProvider));
        }

        public void PlaySound(AudioClip sound, Vector3 position)
        {
            if (_soundSourceProvider.TryGetSoundSource(out SoundSourceMB soundSource))
            {
                soundSource.transform.position = position;
                soundSource.PlaySound(sound);
            }
        }
    }
}