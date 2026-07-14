using UnityEngine;

namespace AudioClipProvider
{
    //[CreateAssetMenu(fileName = "New Implementation Audio Clip Provider", menuName = "Audio Clip Provider/Implementation")]
    public abstract class AAudioClipProviderSO : ScriptableObject, IAudioClipProvider
    {
        public abstract bool TryGetAudioClip(out AudioClip clip);
    }
}