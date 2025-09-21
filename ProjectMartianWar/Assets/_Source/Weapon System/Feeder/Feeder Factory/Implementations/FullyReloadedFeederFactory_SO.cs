using UnityEngine;
using WeaponSystem.Feeder.Implementations;

namespace WeaponSystem.Feeder.FeederFactory.Implementations
{
    [CreateAssetMenu(fileName = "New Fully Reloaded Feeder SO", menuName = "Weapon System/Feeder/Fully Reloaded Feeder")]
    public class FullyReloadedFeederFactory_SO : AFeederFactory_SO
    {
        [SerializeField] private int capacity;

        public override IFeeder CreateFeeder()
        {
            return new FullyReloadedFeeder(capacity);
        }
    }
}