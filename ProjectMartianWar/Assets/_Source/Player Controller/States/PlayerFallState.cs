using UnityEngine;

namespace PlayerController
{
    public class PlayerFallState : APlayerState
    {
        public PlayerFallState(PlayerController_MB context) : base(context)
        {
        }

        public override void Enter()
        {
            //Debug.Log("Fall");
        }

        public override void Update()
        {
            // Free fall acceleration
            Context.VerticalVelocity = Mathf.MoveTowards(Context.AppliedVelocity.y, Context.FreeFallTerminalVelocity, Context.FreeFallAcceleration * Time.deltaTime);
        }

        public override void Exit()
        {

        }
    }
}