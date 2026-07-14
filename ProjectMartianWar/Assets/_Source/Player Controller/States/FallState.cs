using UnityEngine;

namespace PlayerController
{
    public class FallState : APlayerState
    {
        public FallState(HumanoidBodyControllerMB context) : base(context)
        {
        }

        private float VerticalVelocity { get => Context.VerticalVelocity; set => Context.VerticalVelocity = value; }
        private float FreeFallAcceleration => Context.FreeFallAcceleration;
        private float FreeFallTerminalVelocity => Context.FreeFallTerminalVelocity;

        public override void Enter()
        {
            //Debug.Log("Fall");
        }

        public override void Update()
        {
            float deltaVerticalVelocity = FreeFallAcceleration * Time.deltaTime;
            VerticalVelocity = Mathf.MoveTowards(VerticalVelocity, FreeFallTerminalVelocity, deltaVerticalVelocity);
        }

        public override void Exit()
        {

        }
    }
}