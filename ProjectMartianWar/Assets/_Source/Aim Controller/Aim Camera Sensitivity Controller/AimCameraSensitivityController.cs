using PlayerCameraRotation;
using System;

namespace AimController
{
    public class AimCameraSensitivityController : IAimController
    {
        private readonly PlayerCameraRotationController_MB _playerCameraRotationController;
        private readonly float _defaultSensitivity;
        private readonly float _aimingSensitivity;

        public AimCameraSensitivityController(PlayerCameraRotationController_MB playerCameraRotationController, float defaultSensitivity, float aimingSensitivity)
        {
            _playerCameraRotationController = playerCameraRotationController != null ? playerCameraRotationController : throw new ArgumentNullException(nameof(playerCameraRotationController));
            _defaultSensitivity = defaultSensitivity;
            _aimingSensitivity = aimingSensitivity;
        }

        public void StartAiming()
        {
            _playerCameraRotationController.CameraSensitivity = _aimingSensitivity;
        }

        public void StopAiming()
        {
            _playerCameraRotationController.CameraSensitivity = _defaultSensitivity;
        }
    }
}