using UnityEngine;

namespace SoundPlayerSystem
{
    public interface ISoundPlayer
    {
        void PlaySound(AudioClip sound, Vector3 position);
    }
}