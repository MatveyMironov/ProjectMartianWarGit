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
            Vector2 moveDirection = value.Get<Vector2>();
            //Debug.Log($"Move input: {moveDirection}");
            playerController.Move(moveDirection);
        }

        public void OnLook(InputValue value)
        {
            Vector2 lookDirection = value.Get<Vector2>();
            //Debug.Log($"Look input: {lookDirection}");
            cameraRotationController.RotateCamera(lookDirection);
        }

        public void OnJump(InputValue value)
        {
            bool jump = value.isPressed;
            //Debug.Log($"Jump input: {jump}");
            playerController.Jump(jump);
        }

        public void OnSprint(InputValue value)
        {
            bool sprint = value.isPressed;
            //Debug.Log($"Sprint input: {sprint}");
            playerController.Sprint(sprint);
        }

        public void OnAim(InputValue value)
        {
            bool aim = value.isPressed;
            //Debug.Log($"Aim input: {aim}");
            playerController.Aim(aim);
        }

        public void OnShoot(InputValue value)
        {
            bool shoot = value.isPressed;
            //Debug.Log($"Shoot input: {shoot}");
            playerController.Shoot(shoot);
        }

        public void OnReload(InputValue value)
        {
            bool reload = value.isPressed;
            //Debug.Log($"Reload input: {reload}");
            playerController.Reload(reload);
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            //Debug.Log($"Application focus: {hasFocus}");
            Cursor.lockState = hasFocus ? CursorLockMode.Locked : CursorLockMode.None; ;
        }
    }
}