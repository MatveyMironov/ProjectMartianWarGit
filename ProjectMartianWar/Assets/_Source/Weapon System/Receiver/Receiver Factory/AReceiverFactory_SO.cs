using UnityEngine;
using WeaponSystem.Feeder;
using WeaponSystem.Shooter;

namespace WeaponSystem.Receiver.ReceiverFactory
{
    public abstract class AReceiverFactory_SO : ScriptableObject, IReceiverFactory
    {
        public abstract IReceiver CreateReceiver(IShooter shooter, IFeeder feeder);
    }
}
