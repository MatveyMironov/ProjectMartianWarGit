using PositionProvider;
using System;
using UnityEngine;
using WeaponSystem.Feeder;
using WeaponSystem.Receiver;
using WeaponSystem.Shooter;
using WeaponSystem.WeaponMechanism.WeaponMechanismFactory;

namespace WeaponSystem.WeaponMechanism.WeaponController
{
    public class WeaponController_MB : MonoBehaviour, IFeederExposedData
    {
        [Header("Mechanism")]
        [SerializeField] private AWeaponMechanismFactory_SO weaponMechanismFactory;

        [Header("References")]
        [SerializeField] private Transform muzzle;
        [SerializeField] private APositionProvider_MB aimPositionProvider;

        private IWeaponMechanism _weaponMechanism;

        public int LoadedAmmunitionCount => _weaponMechanism.LoadedAmmunitionCount;

        public event Action<int> OnLoadedAmmunitionCountChanged
        {
            add => _weaponMechanism.OnLoadedAmmunitionCountChanged += value;
            remove => _weaponMechanism.OnLoadedAmmunitionCountChanged -= value;
        }

        private void Awake()
        {
            _weaponMechanism = weaponMechanismFactory.CreateWeaponMechanism(muzzle, aimPositionProvider);
        }

        private void Update()
        {
            _weaponMechanism.FunctioningTick();
        }

        public void PullTheTrigger() => _weaponMechanism.PullTheTrigger();

        public void ReleaseTheTrigger() => _weaponMechanism.ReleaseTheTrigger();

        public void StartReload() => _weaponMechanism.StartReload();

        public void FinishReload() => _weaponMechanism.FinishReload();

        public void Charge() => _weaponMechanism.Charge();
    }
}