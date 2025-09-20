using PlayerCameraRotation;
using UnityEngine;

namespace AimController
{
    public class AimCameraSensitivityController_MB : AAimController_MB
    {
        [SerializeField] private PlayerCameraRotationController_MB playerCameraRotationController;
        [SerializeField] private float defaultSensitivity;
        [SerializeField] private float aimingSensitivity;

        public AimCameraSensitivityController _aimCameraSensitivityController;
        public AimCameraSensitivityController AimCameraSensitivityController
        {
            get
            {
                _aimCameraSensitivityController ??= new(playerCameraRotationController, defaultSensitivity, aimingSensitivity);

                return _aimCameraSensitivityController;
            }
        }

        public override void StartAiming() => AimCameraSensitivityController.StartAiming();

        public override void StopAiming() => AimCameraSensitivityController.StopAiming();
    }
}