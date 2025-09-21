using WeaponSystem.Feeder;
using WeaponSystem.Shooter;

namespace WeaponSystem.Receiver.Implementations
{
    internal class FullyAutomaticReceiver : AAutomaticReceiver
    {
        public FullyAutomaticReceiver(IShooter shooter, IFeeder feeder, int rateOfFire) : base(shooter, feeder, rateOfFire)
        {
        }

        protected override bool IsDischargingAutomatically { get => true; }
    }
}