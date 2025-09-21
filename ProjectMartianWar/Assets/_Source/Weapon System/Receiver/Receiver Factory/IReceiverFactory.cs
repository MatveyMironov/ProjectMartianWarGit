using WeaponSystem.Feeder;
using WeaponSystem.Shooter;

namespace WeaponSystem.Receiver.ReceiverFactory
{
    public interface IReceiverFactory
    {
        public IReceiver CreateReceiver(IShooter shooter, IFeeder feeder);
    }
}
