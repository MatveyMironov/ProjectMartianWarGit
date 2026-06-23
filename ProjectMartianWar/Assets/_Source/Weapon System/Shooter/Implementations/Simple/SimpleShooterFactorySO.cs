using PositionProvider;
using UnityEngine;
using WeaponSystem.Shot;

namespace WeaponSystem.Shooter.Implementations.Simple
{
    [CreateAssetMenu(fileName = "New Simple Shooter Factory", menuName = "Weapon System/Shooter Factory/Simple Shooter")]
    public class SimpleShooterFactorySO : AShooterFactorySO
    {
        [SerializeField] private AShotSO shot;

        public override IShooter CreateShooter(Transform muzzle, IPositionProvider aimPositionProvider)
        {
            return new SimpleShooter(shot, muzzle, aimPositionProvider);
        }
    }
}