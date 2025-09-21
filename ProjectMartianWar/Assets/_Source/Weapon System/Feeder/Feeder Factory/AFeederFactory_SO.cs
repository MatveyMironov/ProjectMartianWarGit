using UnityEngine;

namespace WeaponSystem.Feeder.FeederFactory
{
    public abstract class AFeederFactory_SO : ScriptableObject, IFeederFactory
    {
        public abstract IFeeder CreateFeeder();
    }
}
