using UnityEngine;

namespace AudioClipProvider
{
    [CreateAssetMenu(fileName = "New Random Audio Clip Provider", menuName = "Audio Clip Provider/Random")]
    public class RandomAudioClipProviderSO : AAudioClipProviderSO
    {
        [SerializeField] private AudioClip[] clips = new AudioClip[0];

        public override bool TryGetAudioClip(out AudioClip clip)
        {
            int clipsCount = clips.Length;

            if (clipsCount == 0)
            {
                clip = null;
                return false;
            }

            int index = Random.Range(0, clipsCount);
            clip = clips[index];
            return true;
        }
    }
}