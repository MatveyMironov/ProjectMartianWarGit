using UnityEngine;

namespace WeaponSystem.Shooter
{
    //[CreateAssetMenu(fileName = "New Implementation Shooter", menuName = "Weapon System/Shooter Factory/Implementation")]
    public abstract class AShooterFactorySO : ScriptableObject
    {
        public abstract IShooter CreateShooter(Transform muzzle);
    }
}