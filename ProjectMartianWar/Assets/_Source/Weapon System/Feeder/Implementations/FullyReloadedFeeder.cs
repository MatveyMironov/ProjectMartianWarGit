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

        public int StoredAmmunition { get; private set; }
        public event Action<int> OnStoredAmmunitionChanged;

        public void StartReload()
        {
            Empty();
        }

        public void FinishReload()
        {
            int addedAmmunition = _capacity;
            StoredAmmunition = addedAmmunition;
            OnStoredAmmunitionChanged?.Invoke(addedAmmunition);
        }

        public void Empty()
        {
            int removedAmmunition = StoredAmmunition;
            StoredAmmunition = 0;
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