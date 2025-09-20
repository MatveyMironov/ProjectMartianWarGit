using Cinemachine;
using UnityEngine;

namespace AimController
{
    public class AimCameraController_MB : AAimController_MB
    {
        [SerializeField] private CinemachineVirtualCamera playerAimCamera;

        private AimCameraController _aimCameraController;
        private AimCameraController AimCameraController
        {
            get
            {
                _aimCameraController ??= new(playerAimCamera);

                return _aimCameraController;
            }
        }

        public override void StopAiming() => AimCameraController.StopAiming();
        public override void StartAiming() => AimCameraController.StartAiming();
    }
}