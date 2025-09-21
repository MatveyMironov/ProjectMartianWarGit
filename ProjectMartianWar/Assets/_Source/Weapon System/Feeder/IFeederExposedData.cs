using System;

namespace WeaponSystem.Feeder
{
    public interface IFeederExposedData
    {
        public int LoadedAmmunitionCount { get; }
        public event Action<int> OnLoadedAmmunitionCountChanged;
    }
}
