using UnityEngine;

namespace PlayerController
{
    public class PlayerReloadingState : APlayerState
    {
        public PlayerReloadingState(PlayerController_MB context) : base(context)
        {
        }

        public override void Enter()
        {
            //Debug.Log("Reloading");
            Context.Animator.SetBool(Context.AnimatorReloadingHash, true);
            Context.AimRigTargetWeight = 0.0f;
            Context.IsReloadingFinished = false;
            Context.IsLeftHandGripping = false;
        }

        public override void Update()
        {

        }

        public override void Exit()
        {
            Context.Animator.SetBool(Context.AnimatorReloadingHash, false);
            Context.AimRigTargetWeight = 1.0f;
            Context.IsLeftHandGripping = true;
        }

        public bool IsReloadingFinished()
        {
            return Context.IsReloadingFinished;
        }

        public bool CanReload()
        {
            return Context.WeaponController.ControledWeaponMechanism != null;
        }
    }
}
