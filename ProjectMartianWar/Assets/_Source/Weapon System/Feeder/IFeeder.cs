using System;

namespace WeaponSystem.Feeder
{
    public interface IFeeder
    {
        public int StoredAmmunition { get; }
        public event Action<int> OnStoredAmmunitionChanged;

        public void StartReload();
        public void FinishReload();
        public void Empty();
        public void Remove(int ammunition);
    }
}
