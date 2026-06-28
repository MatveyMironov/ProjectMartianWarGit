using UnityEngine;

namespace SoundEffectSystem
{
    [CreateAssetMenu(fileName = "New Sound Effect Pool", menuName = "Sound Effect System/Sound Effect Pool")]
    public class SoundEffectPoolSO : ScriptableObject, ISoundPlayerPool
    {
        [SerializeField] private SoundEffectMB soundEffectPrefab;
        [SerializeField] private int initialSize;
        [SerializeField] private int increaseSize;

        private ISoundPlayerPool _soundPlayerPool;
        public ISoundPlayerPool SoundPlayerPool
        {
            get
            {
                if (_soundPlayerPool == null)
                {
                    GameObject soundEffectsRoot = new("Sound Effects");
                    DontDestroyOnLoad(soundEffectsRoot);
                    _soundPlayerPool = new SoundPlayerPool(soundEffectPrefab,
                                                           soundEffectsRoot.transform,
                                                           initialSize,
                                                           increaseSize);
                }

                return _soundPlayerPool;
            }
        }

        public SoundEffectMB GetSoundPlayer()
        {
            return SoundPlayerPool.GetSoundPlayer();
        }

        public void ReleaseSoundPlayer(SoundEffectMB soundPlayer)
        {
            SoundPlayerPool.ReleaseSoundPlayer(soundPlayer);
        }
    }
}