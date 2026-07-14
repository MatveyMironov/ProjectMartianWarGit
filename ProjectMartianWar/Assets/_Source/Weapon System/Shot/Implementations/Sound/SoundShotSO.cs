using SoundPlayerSystem;
using UnityEngine;

namespace WeaponSystem.Shot.Implementations.Sound
{
    [CreateAssetMenu(fileName = "New Sound Shot", menuName = "Weapon System/Shot/Sound")]
    public class SoundShotSO : AShotSO
    {
        [SerializeField] private SoundPlayerSO soundEffectPlayer;
        [SerializeField] private AudioClip sound;

        protected override IShot CreateShot()
        {
            return new SoundShot(soundEffectPlayer, sound);
        }
    }
}