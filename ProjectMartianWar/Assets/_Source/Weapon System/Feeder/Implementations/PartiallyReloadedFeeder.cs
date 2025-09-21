using System;

namespace WeaponSystem.Feeder.Implementations
{
    internal class PartiallyReloadedFeeder : IFeeder
    {
        private readonly int _capacity;
        private readonly int _singleLoad;

        public PartiallyReloadedFeeder(int capacity, int singleLoad)
        {
            _capacity = capacity;
            _singleLoad = singleLoad;
        }

        public int LoadedAmmunitionCount { get; private set; }
        public event Action<int> OnLoadedAmmunitionCountChanged;

        public void StartReload()
        {

        }

        public void FinishReload()
        {
            if (LoadedAmmunitionCount == _capacity)
                return;

            int availableSpace = _capacity - LoadedAmmunitionCount;
            int addedAmmunition = (_singleLoad <= availableSpace) ? _singleLoad : availableSpace;
            LoadedAmmunitionCount += addedAmmunition;
            OnLoadedAmmunitionCountChanged?.Invoke(addedAmmunition);
        }

        public void Empty()
        {
            int removedAmmunition = (_singleLoad <= LoadedAmmunitionCount) ? _singleLoad : LoadedAmmunitionCount;
            LoadedAmmunitionCount -= removedAmmunition;
            OnLoadedAmmunitionCountChanged?.Invoke(-removedAmmunition);
        }

        public void Remove(int removedAmmunition)
        {
            if (removedAmmunition > LoadedAmmunitionCount)
                return;
            LoadedAmmunitionCount -= removedAmmunition;
            OnLoadedAmmunitionCountChanged?.Invoke(-removedAmmunition);
        }
    }
}
