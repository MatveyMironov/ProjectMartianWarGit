using UnityEngine;

namespace PlayerController
{
    public class PlayerIdleState : APlayerState
    {
        public PlayerIdleState(PlayerController_MB context) : base(context)
        {
        }

        public override void Enter()
        {
            //Debug.Log("Idle");

            Context.TargetSpeed = 0.0f;
        }

        public override void Exit()
        {

        }

        public override void Update()
        {

        }
    }
}