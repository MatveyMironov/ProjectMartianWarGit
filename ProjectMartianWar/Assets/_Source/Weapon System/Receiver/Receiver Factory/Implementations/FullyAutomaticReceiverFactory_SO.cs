using UnityEngine;
using WeaponSystem.Feeder;
using WeaponSystem.Receiver.Implementations;
using WeaponSystem.Shooter;

namespace WeaponSystem.Receiver.ReceiverFactory.Implementations
{
    [CreateAssetMenu(fileName = "New Fully Automatic Receiver SO", menuName = "Weapon System/Receiver/Fully Automatic Receiver")]
    public class FullyAutomaticReceiverFactory_SO : AReceiverFactory_SO
    {
        [Tooltip("Shots per minute")]
        [SerializeField] private int rateOfFire;

        public override IReceiver CreateReceiver(IShooter shooter, IFeeder feeder)
        {
            return new FullyAutomaticReceiver(shooter, feeder, rateOfFire);
        }
    }
}