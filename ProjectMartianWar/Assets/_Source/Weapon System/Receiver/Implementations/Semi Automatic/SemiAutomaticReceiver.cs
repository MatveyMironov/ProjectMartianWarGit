using WeaponSystem.Feeder;
using WeaponSystem.Shooter;

namespace WeaponSystem.Receiver.Implementations
{
    internal class SemiAutomaticReceiver : AAutomaticReceiver
    {
        public SemiAutomaticReceiver(IShooter shooter, IFeeder feeder, int rateOfFire) : base(shooter, feeder, rateOfFire)
        {
        }

        protected override bool IsDischargingAutomatically { get => false; }
    }
}
