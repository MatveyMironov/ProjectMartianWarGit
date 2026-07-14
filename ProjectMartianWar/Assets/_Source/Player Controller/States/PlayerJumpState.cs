using UnityEngine;

namespace PlayerController
{
    public class PlayerJumpState : APlayerState
    {
        public PlayerJumpState(HumanoidBodyControllerMB context) : base(context)
        {
        }

        private bool IsJumping { get => Context.IsJumping; set => Context.IsJumping = value; }
        private float VerticalVelocity { get => Context.VerticalVelocity; set => Context.VerticalVelocity = value; }

        private Animator Animator => Context.Animator;
        private int AnimatorJumpHash => Context.AnimatorJumpHash;

        private float JumpHeight => Context.JumpHeight;
        private float FreeFallAcceleration => Context.FreeFallAcceleration;

        public override void Enter()
        {
            //Debug.Log("Jump");
            IsJumping = false;
            VerticalVelocity = Mathf.Sqrt(JumpHeight * -2.0f * FreeFallAcceleration); // Sqrt(h * -2 * g) = velocity to reach desired height
            Animator.SetTrigger(AnimatorJumpHash);
        }

        public override void Update()
        {

        }

        public override void Exit()
        {

        }
    }
}