using UnityEngine;
using WeaponSystem.Projectile;
using WeaponSystem.Shot;

namespace WeaponSystem.Shooter.Implementations.Elisium
{
    [CreateAssetMenu(fileName = "New Elisium Shooter", menuName = "Weapon System/Shooter/Elisium")]
    public class ElisiumShooterFactorySO : AShooterFactorySO
    {
        [SerializeField] private ProjectileLauncherSO projectileLauncher;
        [SerializeField] private AShotSO explosion;
        [SerializeField] private float explosionDistanceFromTarget;

        public override IShooter CreateShooter(Transform muzzle)
        {
            return new ElisiumShooter(muzzle,
                                      projectileLauncher,
                                      explosion,
                                      explosionDistanceFromTarget);
        }
    }
}