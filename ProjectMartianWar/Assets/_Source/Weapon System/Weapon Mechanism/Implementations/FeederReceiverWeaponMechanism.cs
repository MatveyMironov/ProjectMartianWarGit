using PositionProvider;
using System;
using UnityEngine;
using WeaponSystem.Feeder;
using WeaponSystem.Receiver;

namespace WeaponSystem.WeaponMechanism.Implementations
{
    public class FeederReceiverWeaponMechanism : IWeaponMechanism
    {
        private readonly IFeeder _feeder;
        private readonly IReceiver _receiver;

        private readonly Transform _muzzle;
        private readonly APositionProvider_MB _aimPositionProvider;

        public FeederReceiverWeaponMechanism(IFeeder feeder, IReceiver receiver, Transform muzzle, APositionProvider_MB aimPositionProvider)
        {
            _feeder = feeder ?? throw new ArgumentNullException(nameof(feeder));
            _receiver = receiver ?? throw new ArgumentNullException(nameof(receiver));
            _muzzle = muzzle != null ? muzzle : throw new ArgumentNullException(nameof(muzzle));
            _aimPositionProvider = aimPositionProvider != null ? aimPositionProvider : throw new ArgumentNullException(nameof(aimPositionProvider));
        }

        public int LoadedAmmunitionCount => _feeder.LoadedAmmunitionCount;
        public event Action<int> OnLoadedAmmunitionCountChanged
        {
            add => _feeder.OnLoadedAmmunitionCountChanged += value;
            remove => _feeder.OnLoadedAmmunitionCountChanged -= value;
        }

        public void FunctioningTick()
        {
            Vector3 muzzlePosition = _muzzle.position;
            Vector3 muzzleDirection = (_aimPositionProvider.Position - muzzlePosition).normalized;
            Quaternion muzzleRotation = Quaternion.LookRotation(muzzleDirection, Vector3.up);
            _receiver?.FunctioningTick(muzzlePosition, muzzleRotation);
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