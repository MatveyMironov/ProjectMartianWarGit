using PositionProvider;
using UnityEngine;

namespace WeaponSystem.Shooter
{
    //[CreateAssetMenu(fileName = "New Implementation Shooter Factory", menuName = "Weapon System/Shooter Factory/Implementation Shooter")]
    public abstract class AShooterFactorySO : ScriptableObject
    {
        public abstract IShooter CreateShooter(Transform muzzle, IPositionProvider aimPositionProvider);
    }
}