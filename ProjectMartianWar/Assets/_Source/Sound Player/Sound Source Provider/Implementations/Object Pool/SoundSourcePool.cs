using ObjectPoolSystem;
using UnityEngine;

namespace SoundPlayerSystem
{
    public class SoundSourcePool : AGenericPool<SoundSourceMB>
    {
        private readonly SoundSourceMB _soundSourcePrefab;
        private readonly Transform _soundSourceRoot;

        public SoundSourcePool(SoundSourceMB soundSourcePrefab,
                               Transform soundSourceRoot,
                               int initialSize,
                               int extentionSize,
                               int maxSize) : base(initialSize, extentionSize, maxSize)
        {
            _soundSourcePrefab = soundSourcePrefab != null ? soundSourcePrefab : throw new System.ArgumentNullException(nameof(soundSourcePrefab));
            _soundSourceRoot = soundSourceRoot != null ? soundSourceRoot : throw new System.ArgumentNullException(nameof(soundSourceRoot));

            Initialize();
        }

        protected override SoundSourceMB CreateObject()
        {
            return Object.Instantiate(_soundSourcePrefab, _soundSourceRoot);
        }
    }
}