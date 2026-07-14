using ObjectPoolSystem;
using System;
using System.Collections;
using UnityEngine;

namespace SoundPlayerSystem
{
    public class SoundSourceMB : MonoBehaviour, IPoolable<SoundSourceMB>
    {
        [SerializeField] private AudioSource audioSource;

        public event Action<SoundSourceMB> OnObjectDisabled;

        public void PlaySound(AudioClip sound)
        {
            audioSource.PlayOneShot(sound);
            StartCoroutine(DisablingAfterDelay(sound.length));
        }

        private IEnumerator DisablingAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            OnObjectDisabled?.Invoke(this);
        }
    }
}