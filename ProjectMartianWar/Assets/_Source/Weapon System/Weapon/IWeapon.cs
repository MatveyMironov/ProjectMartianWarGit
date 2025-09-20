namespace WeaponSystem.Weapon
{
    public interface IWeapon
    {
        public void PullTheTrigger();
        public void ReleaseTheTrigger();
        public void StartReload();
        public void FinishReload();
        public void Charge();
    }
}
