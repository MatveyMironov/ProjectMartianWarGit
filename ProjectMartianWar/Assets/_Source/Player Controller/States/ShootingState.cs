using WeaponSystem.WeaponController;

namespace PlayerController
{
    public class ShootingState : APlayerState
    {
        public ShootingState(HumanoidBodyControllerMB context) : base(context)
        {
        }

        private WeaponController_MB WeaponController => Context.WeaponController;
        
        public override void Enter()
        {
            //Debug.Log("Shooting");
            PullWeaponTrigger();

            void PullWeaponTrigger()
            {
                WeaponController.PullTheTrigger();
            }
        }


        public override void Update()
        {

        }

        public override void Exit()
        {
            ReleaseWeaponTrigger();

            void ReleaseWeaponTrigger()
            {
                WeaponController.ReleaseTheTrigger();
            }
        }

        public bool CanShoot()
        {
            return WeaponController.ControledWeaponMechanism != null;
        }
    }
}
