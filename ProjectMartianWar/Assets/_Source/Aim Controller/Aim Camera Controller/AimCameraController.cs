using Cinemachine;
using System;

namespace AimController
{
    public class AimCameraController : IAimController
    {
        private readonly CinemachineVirtualCamera _playerAimCamera;

        public AimCameraController(CinemachineVirtualCamera playerAimCamera)
        {
            _playerAimCamera = playerAimCamera != null ? playerAimCamera : throw new ArgumentNullException(nameof(playerAimCamera));
        }

        public void StartAiming()
        {
            _playerAimCamera.enabled = true;
        }

        public void StopAiming()
        {
            _playerAimCamera.enabled = false;
        }
    }
}