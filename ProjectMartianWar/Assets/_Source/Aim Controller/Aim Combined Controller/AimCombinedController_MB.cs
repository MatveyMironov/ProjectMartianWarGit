using UnityEngine;

namespace AimController
{
    public class AimCombinedController_MB : AAimController_MB
    {
        [SerializeField] private AAimController_MB[] aimControllers = new AAimController_MB[0];

        private AimCombinedController _aimCombinedController;
        public AimCombinedController AimCombinedController
        {
            get
            {
                _aimCombinedController ??= new(aimControllers);
                return _aimCombinedController;
            }
        }

        public override void StartAiming() => AimCombinedController.StartAiming();

        public override void StopAiming() => AimCombinedController.StopAiming();
    }
}