using UnityEngine;

namespace WeaponSystem.Shooter.ShooterFactory
{
    public abstract class AShooterFactory_SO : ScriptableObject, IShooterFactory
    {
        public abstract IShooter CreateShooter();
    }
}
