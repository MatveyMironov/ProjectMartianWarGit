namespace PlayerController
{
    public class SprintingState : APlayerState
    {
        public SprintingState(HumanoidBodyControllerMB context) : base(context)
        {
        }

        private float TargetSpeed { get => Context.TargetSpeed; set => Context.TargetSpeed = value; }
        private float SprintingSpeed => Context.SprintingSpeed;

        public override void Enter()
        {
            //Debug.Log("Sprinting");
            SetSprintingSpeed();

            void SetSprintingSpeed()
            {
                TargetSpeed = SprintingSpeed;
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