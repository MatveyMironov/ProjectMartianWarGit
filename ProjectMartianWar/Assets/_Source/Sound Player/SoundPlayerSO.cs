using UnityEngine;

namespace SoundPlayerSystem
{
    [CreateAssetMenu(fileName = "New Sound Player", menuName = "Sound Player System/Sound Player")]
    public class SoundPlayerSO : ScriptableObject, ISoundPlayer
    {
        [SerializeField] private ASoundSourceProviderSO soundSourceProvider;

        private ISoundPlayer _soundPlayer;
        public ISoundPlayer SoundPlayer
        {
            get => _soundPlayer ??= new SoundPlayer(soundSourceProvider);
        }

        public void PlaySound(AudioClip sound, Vector3 position)
        {
            SoundPlayer.PlaySound(sound, position);
        }
    }
}