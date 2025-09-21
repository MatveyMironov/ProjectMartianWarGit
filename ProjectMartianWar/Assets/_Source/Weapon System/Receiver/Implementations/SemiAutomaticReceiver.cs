using WeaponSystem.Feeder;
using WeaponSystem.Shooter;

namespace WeaponSystem.Receiver.Implementations
{
    internal class SemiAutomaticReceiver : AAutomaticReceiver
    {
        public SemiAutomaticReceiver(int rateOfFire, IShooter shooter, IFeeder feeder) : base(rateOfFire, shooter, feeder)
        {
        }

        protected override bool IsDischargingAutomatically { get => false; }
    }
}
