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

        public int StoredAmmunition { get; private set; }
        public event Action<int> OnStoredAmmunitionChanged;

        public void StartReload()
        {

        }

        public void FinishReload()
        {
            if (StoredAmmunition == _capacity)
                return;

            int availableSpace = _capacity - StoredAmmunition;
            int addedAmmunition = (_singleLoad <= availableSpace) ? _singleLoad : availableSpace;
            StoredAmmunition += addedAmmunition;
            OnStoredAmmunitionChanged?.Invoke(addedAmmunition);
        }

        public void Empty()
        {
            int removedAmmunition = (_singleLoad <= StoredAmmunition) ? _singleLoad : StoredAmmunition;
            StoredAmmunition -= removedAmmunition;
            OnStoredAmmunitionChanged?.Invoke(-removedAmmunition);
        }

        public void Remove(int removedAmmunition)
        {
            if (removedAmmunition > StoredAmmunition)
                return;
            StoredAmmunition -= removedAmmunition;
            OnStoredAmmunitionChanged?.Invoke(-removedAmmunition);
        }
    }
}
