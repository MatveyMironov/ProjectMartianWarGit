using UnityEngine;

namespace PlayerController
{
    public class PlayerJumpState : APlayerState
    {
        public PlayerJumpState(PlayerController_MB context) : base(context)
        {
        }

        public override void Enter()
        {
            //Debug.Log("Jump");

            Context.IsJumping = false;

            // Sqrt(h * -2 * g) = velocity to reach desired height
            Context.VerticalVelocity = Mathf.Sqrt(Context.JumpHeight * -2.0f * Context.FreeFallAcceleration);

            Context.Animator.SetTrigger(Context.AnimatorJumpHash);
        }

        public override void Update()
        {

        }

        public override void Exit()
        {

        }
    }
}