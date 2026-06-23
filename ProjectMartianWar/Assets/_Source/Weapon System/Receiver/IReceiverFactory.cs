using WeaponSystem.Feeder;
using WeaponSystem.Shooter;

namespace WeaponSystem.Receiver
{
    public interface IReceiverFactory
    {
        public IReceiver CreateReceiver(IShooter shot, IFeeder feeder);
    }
}