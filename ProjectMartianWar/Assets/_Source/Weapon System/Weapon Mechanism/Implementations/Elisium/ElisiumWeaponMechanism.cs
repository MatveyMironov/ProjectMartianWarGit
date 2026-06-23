using PositionProvider;
using System;
using UnityEngine;
using WeaponSystem.Feeder;
using WeaponSystem.Receiver;

namespace WeaponSystem.WeaponMechanism.Implementations.Elisium
{
    public class ElisiumWeaponMechanism : IWeaponMechanism
    {
        private readonly IFeeder _feeder;
        private readonly IReceiver _receiver;
        private readonly ElisiumShot _shot;

        public ElisiumWeaponMechanism(IFeeder feeder,
                                      IReceiver receiver,
                                      ElisiumShot shot)
        {
            _feeder = feeder ?? throw new ArgumentNullException(nameof(feeder));
            _receiver = receiver ?? throw new ArgumentNullException(nameof(receiver));
            _shot = shot;
        }

        public int LoadedAmmunitionCount => _feeder.LoadedAmmunitionCount;
        public event Action<int> OnLoadedAmmunitionCountChanged
        {
            add => _feeder.OnLoadedAmmunitionCountChanged += value;
            remove => _feeder.OnLoadedAmmunitionCountChanged -= value;
        }

        public void FunctioningTick()
        {
            //Vector3 muzzlePosition = _muzzle.position;
            //Vector3 aimPosition = _aimPositionProvider.Position;
            //Vector3 muzzleDirection = (aimPosition - muzzlePosition).normalized;
            //_shot.SetAimPosition(aimPosition);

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