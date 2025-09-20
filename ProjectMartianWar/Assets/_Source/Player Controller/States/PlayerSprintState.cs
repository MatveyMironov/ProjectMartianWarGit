using UnityEngine;

namespace PlayerController
{
    public class PlayerSprintState : APlayerState
    {
        public PlayerSprintState(PlayerController_MB context) : base(context)
        {
        }

        public override void Enter()
        {
            //Debug.Log("Sprint");

            Context.TargetSpeed = Context.SprintingSpeed;
        }

        public override void Update()
        {

        }

        public override void Exit()
        {

        }
    }
}