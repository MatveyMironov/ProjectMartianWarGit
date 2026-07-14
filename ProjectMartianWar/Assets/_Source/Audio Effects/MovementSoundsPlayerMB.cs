using AudioClipProvider;
using SoundPlayerSystem;
using UnityEngine;

namespace MovementSoundsPlayer
{
    public class MovementSoundsPlayerMB : MonoBehaviour
    {
        [Space]
        [SerializeField] private SoundPlayerSO soundPlayer;

        [Header("Audio Clips")]
        [SerializeField] private AAudioClipProviderSO landingSoundProvider;
        [SerializeField] private AAudioClipProviderSO footstepSoundProvider;

        public void OnFootstep(AnimationEvent animationEvent)
        {
            if (animationEvent.animatorClipInfo.weight <= 0.5f) { return; }
            if (TryGetAudioClip(out AudioClip footstepSound))
            {
                PlayAudioClip(footstepSound);
            }

            bool TryGetAudioClip(out AudioClip clip)
            {
                return footstepSoundProvider.TryGetAudioClip(out clip);
            }
        }

        public void OnLand(AnimationEvent animationEvent)
        {
            if (animationEvent.animatorClipInfo.weight <= 0.5f) { return; }
            if (TryGetAudioClip(out AudioClip landingSound))
            {
                PlayAudioClip(landingSound);
            }

            bool TryGetAudioClip(out AudioClip clip)
            {
                return landingSoundProvider.TryGetAudioClip(out clip);
            }
        }

        private void PlayAudioClip(AudioClip clip)
        {
            Vector3 soundPosition = transform.position;
            soundPlayer.PlaySound(clip, soundPosition);
        }
    }
}