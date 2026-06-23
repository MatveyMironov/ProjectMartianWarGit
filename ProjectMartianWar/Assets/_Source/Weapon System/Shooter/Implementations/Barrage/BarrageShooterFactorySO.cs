using PositionProvider;
using UnityEngine;

namespace WeaponSystem.Shooter.Implementations.Barrage
{
    [CreateAssetMenu(fileName = "New Barrage Shooter Factory", menuName = "Weapon System/Shooter Factory/Barrage Shooter")]
    public class BarrageShooterFactorySO : AShooterFactorySO
    {
        [SerializeField] private AShooterFactorySO[] shooterFactories = new AShooterFactorySO[0];
        [SerializeField] private float barrageShotDelay;
        [SerializeField] private MultipleMuzzlesShooterBodyMB bodyPrefab;

        public override IShooter CreateShooter(Transform weaponObjectParent, IPositionProvider aimPositionProvider)
        {
            MultipleMuzzlesShooterBodyMB body = Instantiate(bodyPrefab, weaponObjectParent);
            IShooter[] shooters = CreateBarrageShooters(body, aimPositionProvider);
            return new BarrageShooter(shooters, barrageShotDelay, body);

            IShooter[] CreateBarrageShooters(MultipleMuzzlesShooterBodyMB body, IPositionProvider aimPositionProvider)
            {
                int shootersCount = shooterFactories.Length;
                IShooter[] shooters = new IShooter[shootersCount];

                int currentMuzzleIndex = 0;

                for (int i = 0; i < shootersCount; i++)
                {
                    Transform muzzle = body.Muzzles[currentMuzzleIndex];

                    currentMuzzleIndex++;
                    if (currentMuzzleIndex >= body.Muzzles.Length)
                    {
                        currentMuzzleIndex = 0;
                    }

                    shooters[i] = shooterFactories[i].CreateShooter(muzzle, aimPositionProvider);
                }

                return shooters;
            }
        }
    }
}