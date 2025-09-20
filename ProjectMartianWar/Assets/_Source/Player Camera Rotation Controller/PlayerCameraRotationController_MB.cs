using UnityEngine;

namespace PlayerCameraRotation
{
    public class PlayerCameraRotationController_MB : MonoBehaviour
    {
        [Header("Camera")]
        [Tooltip("The follow target set in the Cinemachine Virtual Camera that the camera will follow")]
        [SerializeField] private Transform cinemachineCameraTarget;
        [Tooltip("How far in degrees can you move the camera up")]
        [SerializeField] private float topClamp = 70.0f;
        [Tooltip("How far in degrees can you move the camera down")]
        [SerializeField] private float bottomClamp = -30.0f;

        private float _cinemachineTargetYaw;
        private float _cinemachineTargetPitch;

        public float CameraSensitivity { get; set; } = 10.0f;

        private void Start()
        {
            _cinemachineTargetYaw = cinemachineCameraTarget.transform.rotation.eulerAngles.y;
        }

        private void LateUpdate()
        {
            RotateCamera();
        }

        public void RotateCamera(Vector2 rotation)
        {
            _cinemachineTargetYaw += rotation.x * CameraSensitivity;
            _cinemachineTargetPitch += rotation.y * CameraSensitivity;

            // Clamp rotations to 360 degrees
            _cinemachineTargetYaw = ClampAngle(_cinemachineTargetYaw, float.MinValue, float.MaxValue);
            _cinemachineTargetPitch = ClampAngle(_cinemachineTargetPitch, bottomClamp, topClamp);

            RotateCamera();

            static float ClampAngle(float lfAngle, float lfMin, float lfMax)
            {
                if (lfAngle < -360.0f) lfAngle += 360.0f;
                if (lfAngle > 360.0f) lfAngle -= 360.0f;
                return Mathf.Clamp(lfAngle, lfMin, lfMax);
            }
        }

        private void RotateCamera()
        {
            cinemachineCameraTarget.rotation = Quaternion.Euler(_cinemachineTargetPitch, _cinemachineTargetYaw, 0.0f);
        }
    }
}