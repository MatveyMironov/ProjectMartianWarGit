using UnityEngine;
using WeaponSystem.Feeder;
using WeaponSystem.Receiver.Implementations;
using WeaponSystem.Shooter;

namespace WeaponSystem.Receiver.ReceiverFactory.Implementations
{
    [CreateAssetMenu(fileName = "New Semi Automatic Receiver SO", menuName = "Weapon System/Receiver/Semi Automatic Receiver")]
    internal class SemiAutomaticReceiverFactory_SO : AReceiverFactory_SO
    {
        [Tooltip("Shots per minute")]
        [SerializeField] private int rateOfFire;

        public override IReceiver CreateReceiver(IShooter shooter, IFeeder feeder)
        {
            return new SemiAutomaticReceiver(shooter, feeder, rateOfFire);
        }
    }
}
