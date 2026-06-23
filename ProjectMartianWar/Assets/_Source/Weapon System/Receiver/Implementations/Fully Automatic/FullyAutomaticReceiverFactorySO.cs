using UnityEngine;
using WeaponSystem.Feeder;
using WeaponSystem.Shooter;

namespace WeaponSystem.Receiver.Implementations
{
    [CreateAssetMenu(fileName = "New Fully Automatic Receiver SO", menuName = "Weapon System/Receiver/Fully Automatic")]
    public class FullyAutomaticReceiverFactorySO : AReceiverFactorySO
    {
        [Tooltip("Shots per minute")]
        [SerializeField] private int rateOfFire;

        public override IReceiver CreateReceiver(IShooter shooter, IFeeder feeder)
        {
            return new FullyAutomaticReceiver(shooter, feeder, rateOfFire);
        }
    }
}