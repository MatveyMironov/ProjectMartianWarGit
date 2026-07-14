using UnityEngine;

namespace SoundPlayerSystem
{
    [CreateAssetMenu(fileName = "New Object Pool Sound Source Provider", menuName = "Sound Player System/Sound Source Provider/Object Pool")]
    public class ObjectPoolSoundSourceProviderSO : ASoundSourceProviderSO
    {
        [SerializeField] private SoundSourceMB soundSourcePrefab;
        [SerializeField] private int objectPoolInitialSize;
        [SerializeField] private int objectPoolExtensionSize;
        [SerializeField] private int objectPoolMaxSize;

        private SoundSourcePool _soundSourcePool;
        private SoundSourcePool SoundSourcePool
        {
            get
            {
                if (_soundSourcePool == null)
                {
                    GameObject soundSourceRootObject = new("Sound Sources");
                    Transform soundSourceRoot = soundSourceRootObject.transform;
                    _soundSourcePool = new(soundSourcePrefab, soundSourceRoot, objectPoolInitialSize, objectPoolExtensionSize, objectPoolMaxSize);
                }

                return _soundSourcePool;
            }
        }

        public override bool TryGetSoundSource(out SoundSourceMB soundSource)
        {
            return SoundSourcePool.TryGetObject(out soundSource);
        }
    }
}