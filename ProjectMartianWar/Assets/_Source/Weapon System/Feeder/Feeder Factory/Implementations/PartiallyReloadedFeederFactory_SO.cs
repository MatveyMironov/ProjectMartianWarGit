using UnityEngine;
using WeaponSystem.Feeder.Implementations;

namespace WeaponSystem.Feeder.FeederFactory.Implementations
{
    [CreateAssetMenu(fileName = "New Partially Reloaded Feeder SO", menuName = "Weapon System/Feeder/Partially Reloaded Feeder")]
    internal class PartiallyReloadedFeederFactory_SO : AFeederFactory_SO
    {
        [SerializeField] private int capacity;
        [SerializeField] private int singleLoad;

        public override IFeeder CreateFeeder()
        {
            return new PartiallyReloadedFeeder(capacity, singleLoad);
        }
    }
}
