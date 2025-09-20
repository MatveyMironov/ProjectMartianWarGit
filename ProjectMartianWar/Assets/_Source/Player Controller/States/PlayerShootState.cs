namespace PlayerController
{
    public class PlayerShootState : APlayerState
    {
        public PlayerShootState(PlayerController_MB context) : base(context)
        {
        }

        public override void Enter()
        {
            Context.ShootingController.WeaponAction1();
        }

        public override void Exit()
        {

        }

        public override void Update()
        {

        }
    }
}