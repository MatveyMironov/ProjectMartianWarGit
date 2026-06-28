using UnityEngine;

namespace SoundEffectSystem
{
    public interface ISoundEffectPlayer
    {
        void PlaySoundEffect(AudioClip sound, Vector3 position);
    }
}