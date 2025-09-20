using UnityEngine;

namespace PlayerController
{
    public class PlayerWalkState : APlayerState
    {
        public PlayerWalkState(PlayerController_MB context) : base(context)
        {
        }

        public override void Enter()
        {
            //Debug.Log("Walk");

            Context.TargetSpeed = Context.WalkingSpeed;
        }

        public override void Update()
        {

        }

        public override void Exit()
        {

        }
    }
}