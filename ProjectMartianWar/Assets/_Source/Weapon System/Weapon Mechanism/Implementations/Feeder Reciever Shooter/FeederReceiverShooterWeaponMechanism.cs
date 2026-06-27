using System;
using WeaponSystem.Feeder;
using WeaponSystem.Receiver;

namespace WeaponSystem.WeaponMechanism.Implementations
{
    public class FeederReceiverShooterWeaponMechanism : IWeaponMechanism
    {
        private readonly IFeeder _feeder;
        private readonly IReceiver _receiver;

        public FeederReceiverShooterWeaponMechanism(IFeeder feeder, IReceiver receiver)
        {
            _feeder = feeder ?? throw new ArgumentNullException(nameof(feeder));
            _receiver = receiver ?? throw new ArgumentNullException(nameof(receiver));
        }

        public int LoadedAmmunitionCount => _feeder.LoadedAmmunitionCount;
        public event Action<int> OnLoadedAmmunitionCountChanged
        {
            add => _feeder.OnLoadedAmmunitionCountChanged += value;
            remove => _feeder.OnLoadedAmmunitionCountChanged -= value;
        }

        public void FunctioningTick()
        {
            _receiver?.FunctioningTick();
        }

        public void PullTheTrigger()
        {
            _receiver?.PullTheTrigger();
        }

        public void ReleaseTheTrigger()
        {
            _receiver?.ReleaseTheTrigger();
        }

        public void StartReload()
        {
            _feeder?.StartReload();
        }

        public void FinishReload()
        {
            _feeder.FinishReload();
        }

        public void Empty()
        {
            _feeder.Empty();
        }

        public void Charge()
        {
            _receiver?.Charge();
        }
    }
}