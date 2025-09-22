using UnityEngine;

namespace PlayerController
{
    public class PlayerShootingState : APlayerState
    {
        public PlayerShootingState(PlayerController_MB context) : base(context)
        {
        }

        public override void Enter()
        {
            //Debug.Log("Shooting");
            Context.WeaponController.PullTheTrigger();
        }

        public override void Update()
        {

        }

        public override void Exit()
        {
            Context.WeaponController.ReleaseTheTrigger();
        }

        public bool CanShoot()
        {
            return Context.WeaponController.ControledWeaponMechanism != null;
        }
    }
}
