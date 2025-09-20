using UnityEngine;
using UnityEngine.Animations.Rigging;

namespace AimController
{
    public class AimAnimatorController_MB : AAimController_MB
    {
        [SerializeField] private Rig aimRig;
        [SerializeField] private float aimTransitionSpeed;

        private AimAnimatorController _aimAnimatorController;
        public AimAnimatorController AimAnimatorController
        {
            get
            {
                _aimAnimatorController ??= new(aimRig, aimTransitionSpeed, this);

                return _aimAnimatorController;
            }
        }

        public override void StartAiming() => AimAnimatorController.StartAiming();
        public override void StopAiming() => AimAnimatorController.StopAiming();
    }
}