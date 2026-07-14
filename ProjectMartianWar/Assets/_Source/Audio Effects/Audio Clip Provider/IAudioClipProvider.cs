using UnityEngine;

namespace AudioClipProvider
{
    public interface IAudioClipProvider
    {
        bool TryGetAudioClip(out AudioClip clip);
    }
}