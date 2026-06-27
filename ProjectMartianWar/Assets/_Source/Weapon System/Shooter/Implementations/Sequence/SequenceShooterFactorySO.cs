using UnityEngine;

namespace WeaponSystem.Shooter.Implementations.Sequence
{
    [CreateAssetMenu(fileName = "New Sequence Shooter Factory", menuName = "Weapon System/Shooter Factory/Sequence Shooter")]
    public class SequenceShooterFactorySO : AShooterFactorySO
    {
        [SerializeField] private AShooterFactorySO[] shooterFactories = new AShooterFactorySO[0];
        [SerializeField] private MultipleMuzzlesShooterBodyMB bodyPrefab;

        public override IShooter CreateShooter(Transform weaponObjectParent)
        {
            MultipleMuzzlesShooterBodyMB body = Instantiate(bodyPrefab, weaponObjectParent);
            IShooter[] shooters = CreateBarrageShooters(body);
            return new SequenceShooter(shooters);

            IShooter[] CreateBarrageShooters(MultipleMuzzlesShooterBodyMB muzzleBlock)
            {
                int shootersCount = shooterFactories.Length;
                IShooter[] shooters = new IShooter[shootersCount];

                int currentMuzzleIndex = -1;

                for (int i = 0; i < shootersCount; i++)
                {
                    currentMuzzleIndex++;
                    if (currentMuzzleIndex >= muzzleBlock.Muzzles.Length)
                    {
                        currentMuzzleIndex = 0;
                    }
                    Transform muzzle = muzzleBlock.Muzzles[currentMuzzleIndex];
                    shooters[i] = shooterFactories[i].CreateShooter(muzzle);
                }

                return shooters;
            }
        }
    }
}