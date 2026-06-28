using System.Collections.Generic;
using UnityEngine;

namespace SoundEffectSystem
{
    public class SoundPlayerPool : ISoundPlayerPool
    {
        private readonly SoundEffectMB _soundPlayerPrefab;
        private readonly Transform _root;

        private readonly int _increaseSize;

        public SoundPlayerPool(SoundEffectMB soundPlayerPrefab,
                               Transform root,
                               int initialSize,
                               int increaseSize)
        {
            _soundPlayerPrefab = soundPlayerPrefab != null ? soundPlayerPrefab : throw new System.ArgumentNullException(nameof(soundPlayerPrefab));
            _root = root != null ? root : throw new System.ArgumentNullException(nameof(root));
            _increaseSize = increaseSize;

            IncreasePool(initialSize);
        }

        private readonly Queue<SoundEffectMB> _availableSoundPlayers = new();

        public SoundEffectMB GetSoundPlayer()
        {
            if (!_availableSoundPlayers.TryDequeue(out SoundEffectMB soundPlayer))
            {
                IncreasePool(_increaseSize);
                soundPlayer = _availableSoundPlayers.Dequeue();
            }

            soundPlayer.OnDeath += ReleaseThisSoundPlayer;
            return soundPlayer;

            void ReleaseThisSoundPlayer()
            {
                soundPlayer.OnDeath -= ReleaseThisSoundPlayer;
                ReleaseSoundPlayer(soundPlayer);
            }
        }

        public void ReleaseSoundPlayer(SoundEffectMB soundPlayer)
        {
            _availableSoundPlayers.Enqueue(soundPlayer);
        }

        private void IncreasePool(int size)
        {
            for (int i = 0; i < size; i++)
            {
                SoundEffectMB soundPlayer = Object.Instantiate(_soundPlayerPrefab, _root);
                _availableSoundPlayers.Enqueue(soundPlayer);
            }
        }
    }
}