using System;

namespace WeaponSystem.Feeder.Implementations
{
    internal class FullyReloadedFeeder : IFeeder
    {
        private readonly int _capacity;

        public FullyReloadedFeeder(int capacity)
        {
            _capacity = capacity;
        }

        public int LoadedAmmunitionCount { get; private set; }
        public event Action<int> OnLoadedAmmunitionCountChanged;

        public void StartReload()
        {
            Empty();
        }

        public void FinishReload()
        {
            int addedAmmunition = _capacity;
            LoadedAmmunitionCount = addedAmmunition;
            OnLoadedAmmunitionCountChanged?.Invoke(addedAmmunition);
        }

        public void Empty()
        {
            int removedAmmunition = LoadedAmmunitionCount;
            LoadedAmmunitionCount = 0;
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