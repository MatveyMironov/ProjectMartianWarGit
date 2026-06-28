using UnityEngine;

namespace WeaponSystem.Shot.Implementations.Decorated
{
    [CreateAssetMenu(fileName = "New Decorated Shot", menuName = "Weapon System/Shot/Decorated/Shot")]
    public class DecoratedShotSO : AShotSO
    {
        [SerializeField] private AShotSO decoratedShot;
        [SerializeField] private AShotDecoratorFactorySO[] decorators = new AShotDecoratorFactorySO[0];

        protected override IShot CreateShot()
        {
            IShot shot = decoratedShot;
            foreach (var decorator in decorators)
            {
                shot = decorator.CreateDecorator(shot);
            }

            return shot;
        }
    }
}