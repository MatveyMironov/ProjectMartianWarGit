using UnityEngine;
using UnityEngine.InputSystem;

namespace CameraRotationSystem
{
    public class CameraRotationInputListenerMB : MonoBehaviour
    {
        [SerializeField] private CameraRotationControllerMB cameraRotationController;

        public void OnLook(InputValue value)
        {
            Vector2 lookDirection = value.Get<Vector2>();
            //Debug.Log($"Look input: {lookDirection}");
            cameraRotationController.RotateCamera(lookDirection);
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            //Debug.Log($"Application focus: {hasFocus}");
            Cursor.lockState = hasFocus ? CursorLockMode.Locked : CursorLockMode.None; ;
        }
    }
}