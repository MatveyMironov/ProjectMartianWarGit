using UnityEngine;
using WeaponSystem.Feeder;
using WeaponSystem.Shooter;

namespace WeaponSystem.Receiver
{
    //[CreateAssetMenu(fileName = "New Implementation Receiver SO", menuName = "Weapon System/Receiver/Implementation")]
    public abstract class AReceiverFactorySO : ScriptableObject, IReceiverFactory
    {
        public abstract IReceiver CreateReceiver(IShooter shot, IFeeder feeder);
    }
}