using WeaponSystem.Feeder;

namespace WeaponSystem.WeaponMechanism
{
    public interface IWeaponMechanism : IFeederExposedData
    {
        public void FunctioningTick();
        public void PullTheTrigger();
        public void ReleaseTheTrigger();
        public void StartReload();
        public void FinishReload();
        public void Empty();
        public void Charge();
    }
}
