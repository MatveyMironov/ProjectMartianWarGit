using UnityEngine;

namespace AudioClipProvider
{
    [CreateAssetMenu(fileName = "New Cimple Audio Clip Provider", menuName = "Audio Clip Provider/Simple")]
    public class SimpleAudioClipProviderSO : AAudioClipProviderSO
    {
        [SerializeField] private AudioClip audioClip;

        public override bool TryGetAudioClip(out AudioClip clip)
        {
            clip = audioClip;
            return clip != null;
        }
    }
}