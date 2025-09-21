using WeaponSystem.Feeder;
using WeaponSystem.Shooter;

namespace WeaponSystem.Receiver.Implementations
{
    internal class FullyAutomaticReceiver : AAutomaticReceiver
    {
        public FullyAutomaticReceiver(int rateOfFire, IShooter shooter, IFeeder feeder) : base(rateOfFire, shooter, feeder)
        {
        }

        protected override bool IsDischargingAutomatically { get => true; }
    }
}