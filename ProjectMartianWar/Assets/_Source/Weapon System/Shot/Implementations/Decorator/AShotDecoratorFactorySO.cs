using UnityEngine;

namespace WeaponSystem.Shot.Implementations.Decorated
{
    //[CreateAssetMenu(fileName = "New Implementation Shot Decorator", menuName = "Weapon System/Shot/Decorated/Implementation")]
    public abstract class AShotDecoratorFactorySO : ScriptableObject
    {
        public abstract AShotDecorator CreateDecorator(IShot decoratedShot);
    }
}