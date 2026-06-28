using System;
using System.Collections;
using UnityEngine;

namespace SoundEffectSystem
{
    public class SoundEffectMB : MonoBehaviour
    {
        [SerializeField] private AudioSource audioSource;

        public event Action OnDeath;

        public void Play(AudioClip sound)
        {
            audioSource.PlayOneShot(sound);
            StartCoroutine(DyingAfterDelay(sound.length));
        }

        private IEnumerator DyingAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            OnDeath?.Invoke();
        }
    }
}