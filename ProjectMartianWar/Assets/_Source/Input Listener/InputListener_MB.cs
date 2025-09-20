using PlayerCameraRotation;
using PlayerController;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InputListener
{
    public class InputListener_MB : MonoBehaviour
    {
        [SerializeField] private PlayerController_MB playerController;
        [SerializeField] private PlayerCameraRotationController_MB cameraRotationController;

        public void OnMove(InputValue value)
        {
            playerController.Move(value.Get<Vector2>());
        }

        public void OnLook(InputValue value)
        {
            cameraRotationController.RotateCamera(value.Get<Vector2>());
        }

        public void OnJump(InputValue value)
        {
            playerController.Jump(value.isPressed);
        }

        public void OnSprint(InputValue value)
        {
            playerController.Sprint(value.isPressed);
        }

        public void OnAim(InputValue value)
        {
            playerController.Aim(value.isPressed);
        }

        public void OnShoot(InputValue value)
        {
            playerController.Shoot(value.isPressed);
        }

        public void OnReload(InputValue value)
        {
            playerController.Reload(value.isPressed);
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            Cursor.lockState = hasFocus ? CursorLockMode.Locked : CursorLockMode.None; ;
        }
    }
}