using UnityEngine;

namespace SoundEffectSystem
{
    [CreateAssetMenu(fileName = "New Sound Effect Player", menuName = "Sound Effect System/Sound Effect Player")]
    public class SoundEffectPlayerSO : ScriptableObject, ISoundEffectPlayer
    {
        [SerializeField] private SoundEffectPoolSO soundEffectPool;

        private ISoundEffectPlayer _soundEffectPlayer;
        public ISoundEffectPlayer SoundEffectPlayer
        {
            get
            {
                return _soundEffectPlayer ??= new SoundEffectPlayer(soundEffectPool);
            }
        }

        public void PlaySoundEffect(AudioClip sound, Vector3 position)
        {
            SoundEffectPlayer.PlaySoundEffect(sound, position);
        }
    }
}