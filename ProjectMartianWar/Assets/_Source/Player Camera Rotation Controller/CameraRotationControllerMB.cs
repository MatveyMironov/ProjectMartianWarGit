using UnityEngine;

namespace CameraRotationSystem
{
    public class CameraRotationControllerMB : MonoBehaviour
    {
        [Tooltip("The follow target set in the Cinemachine Virtual Camera that the camera will follow")]
        [SerializeField] private Transform cinemachineCameraTarget;
        [Tooltip("How far in degrees can you move the camera up")]
        [SerializeField] private float topClamp = 70.0f;
        [Tooltip("How far in degrees can you move the camera down")]
        [SerializeField] private float bottomClamp = -30.0f;

        private float _targetYaw;
        private float _targetPitch;

        public float CameraSensitivity { get; set; } = 10.0f;

        private void Start()
        {
            _targetYaw = cinemachineCameraTarget.transform.rotation.eulerAngles.y;
        }

        private void LateUpdate()
        {
            RotateCamera();
        }

        public void RotateCamera(Vector2 rotation)
        {
            _targetYaw += rotation.x * CameraSensitivity;
            _targetPitch += rotation.y * CameraSensitivity;

            _targetYaw = ClampAngle(_targetYaw, float.MinValue, float.MaxValue);
            _targetPitch = ClampAngle(_targetPitch, bottomClamp, topClamp);

            RotateCamera();

            static float ClampAngle(float lfAngle, float lfMin, float lfMax)
            {
                lfAngle %= 360;
                return Mathf.Clamp(lfAngle, lfMin, lfMax);
            }
        }

        private void RotateCamera()
        {
            cinemachineCameraTarget.rotation = Quaternion.Euler(_targetPitch, _targetYaw, 0.0f);
        }
    }
}