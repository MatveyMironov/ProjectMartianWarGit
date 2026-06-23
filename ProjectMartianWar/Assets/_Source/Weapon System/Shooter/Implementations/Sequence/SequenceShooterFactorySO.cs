using PositionProvider;
using PositionProvider.Implementations.Offset;
using UnityEngine;

namespace WeaponSystem.Shooter.Implementations.Sequence
{
    [CreateAssetMenu(fileName = "New Sequence Shooter Factory", menuName = "Weapon System/Shooter Factory/Sequence Shooter")]
    public class SequenceShooterFactorySO : AShooterFactorySO
    {
        [SerializeField] private AShooterFactorySO[] shooterFactories = new AShooterFactorySO[0];
        [SerializeField] private MultipleMuzzlesShooterBodyMB bodyPrefab;

        public override IShooter CreateShooter(Transform weaponObjectParent, IPositionProvider aimPositionProvider)
        {
            MultipleMuzzlesShooterBodyMB body = Instantiate(bodyPrefab, weaponObjectParent);
            IShooter[] shooters = CreateBarrageShooters(body, aimPositionProvider);
            return new SequenceShooter(shooters);

            IShooter[] CreateBarrageShooters(MultipleMuzzlesShooterBodyMB muzzleBlock, IPositionProvider aimPositionProvider)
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

                    Vector3 aimOffset = muzzle.localPosition;
                    OffsetPositionProvider offsetPositionProvider = new(aimPositionProvider, aimOffset);

                    shooters[i] = shooterFactories[i].CreateShooter(muzzle, offsetPositionProvider);
                }

                return shooters;
            }
        }
    }
}