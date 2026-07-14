namespace PlayerController
{
    public class IdleState : APlayerState
    {
        public IdleState(HumanoidBodyControllerMB context) : base(context)
        {
        }

        private float TargetSpeed { get => Context.TargetSpeed; set => Context.TargetSpeed = value; }

        public override void Enter()
        {
            //Debug.Log("Idle");
            TargetSpeed = 0.0f;
        }

        public override void Exit()
        {

        }

        public override void Update()
        {

        }
    }
}