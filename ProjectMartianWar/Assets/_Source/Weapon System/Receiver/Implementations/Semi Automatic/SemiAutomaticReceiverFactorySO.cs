using UnityEngine;
using WeaponSystem.Feeder;
using WeaponSystem.Shooter;

namespace WeaponSystem.Receiver.Implementations
{
    [CreateAssetMenu(fileName = "New Semi Automatic Receiver SO", menuName = "Weapon System/Receiver/Semi Automatic")]
    internal class SemiAutomaticReceiverFactorySO : AReceiverFactorySO
    {
        [Tooltip("Shots per minute")]
        [SerializeField] private int rateOfFire;

        public override IReceiver CreateReceiver(IShooter shooter, IFeeder feeder)
        {
            return new SemiAutomaticReceiver(shooter, feeder, rateOfFire);
        }
    }
}