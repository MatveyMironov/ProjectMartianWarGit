using CameraRotationSystem;
using System;

namespace AimController
{
    public class AimCameraSensitivityController : IAimController
    {
        private readonly CameraRotationControllerMB _cameraRotationController;
        private readonly float _defaultSensitivity;
        private readonly float _aimingSensitivity;

        public AimCameraSensitivityController(CameraRotationControllerMB cameraRotationController,
                                              float defaultSensitivity,
                                              float aimingSensitivity)
        {
            _cameraRotationController = cameraRotationController != null ? cameraRotationController : throw new ArgumentNullException(nameof(cameraRotationController));
            _defaultSensitivity = defaultSensitivity;
            _aimingSensitivity = aimingSensitivity;
        }

        public void StartAiming()
        {
            _cameraRotationController.CameraSensitivity = _aimingSensitivity;
        }

        public void StopAiming()
        {
            _cameraRotationController.CameraSensitivity = _defaultSensitivity;
        }
    }
}