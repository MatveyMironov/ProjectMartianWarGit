using UnityEngine;
using WeaponSystem.WeaponController;

namespace PlayerController
{
    public class PlayerReloadingState : APlayerState
    {
        public PlayerReloadingState(HumanoidBodyControllerMB context) : base(context)
        {
        }

        private WeaponController_MB WeaponController => Context.WeaponController;

        private Animator Animator => Context.Animator;
        private int AnimatorReloadingHash => Context.AnimatorReloadingHash;

        private float AimRigTargetWeight { get => Context.AimRigTargetWeight; set => Context.AimRigTargetWeight = value; }

        private bool IsLeftHandGripping { get => Context.IsLeftHandGripping; set => Context.IsLeftHandGripping = value; }

        public bool IsReloadingFinished { get => Context.IsReloadingFinished; private set => Context.IsReloadingFinished = value; }

        public override void Enter()
        {
            //Debug.Log("Reloading");
            Animator.SetBool(AnimatorReloadingHash, true);
            AimRigTargetWeight = 0.0f;
            IsReloadingFinished = false;
            IsLeftHandGripping = false;
        }


        public override void Update()
        {

        }

        public override void Exit()
        {
            Animator.SetBool(AnimatorReloadingHash, false);
            AimRigTargetWeight = 1.0f;
            IsLeftHandGripping = true;
        }

        public bool CanReload()
        {
            return WeaponController.ControledWeaponMechanism != null;
        }

    }
}
