using SoundEffectSystem;
using UnityEngine;

namespace WeaponSystem.Shot.Implementations.Decorated.Implementations
{
    [CreateAssetMenu(fileName = "New Sound Shot Decorator", menuName = "Weapon System/Shot/Decorated/Sound")]
    public class SoundShotDecoratorFactorySO : AShotDecoratorFactorySO
    {
        [SerializeField] private SoundEffectPlayerSO soundEffectPlayer;
        [SerializeField] private AudioClip sound;

        public override AShotDecorator CreateDecorator(IShot decoratedShot)
        {
            return new SoundShotDecorator(decoratedShot, soundEffectPlayer, sound);
        }
    }
}