using System;

namespace WeaponSystem.Feeder
{
    public interface IFeeder : IFeederExposedData
    {
        public void StartReload();
        public void FinishReload();
        public void Empty();
        public void Remove(int ammunition);
    }
}
