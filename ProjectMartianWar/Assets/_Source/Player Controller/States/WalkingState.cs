namespace PlayerController
{
    public class WalkingState : APlayerState
    {
        public WalkingState(HumanoidBodyControllerMB context) : base(context)
        {
        }

        private float TargetSpeed {get => Context.TargetSpeed; set => Context.TargetSpeed = value;}
        private float WalkingSpeed => Context.WalkingSpeed;

        public override void Enter()
        {
            //Debug.Log("Walking");
            SetWalkingSpeed();

            void SetWalkingSpeed()
            {
                TargetSpeed = WalkingSpeed;
            }
        }

        public override void Update()
        {

        }

        public override void Exit()
        {

        }
    }
}