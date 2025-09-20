using HierarchicalStateMachine;
using UnityEngine;

namespace PlayerController
{
    public class PlayerAimState : APlayerState
    {
        private readonly StateMachine _stateMachine;

        public PlayerAimState(PlayerController_MB context,
                              PlayerIdleState idleState,
                              PlayerWalkState walkState) : base(context)
        {
            _stateMachine = new();
            _stateMachine.AddAnyTransition(walkState, () => Context.MovementRelativeDirection != Vector2.zero);
            _stateMachine.AddAnyTransition(idleState, () => Context.MovementRelativeDirection == Vector2.zero);
            _stateMachine.SetState(EmptyState.Instance);
        }

        public override void Enter()
        {
            //Debug.Log("Aim");

            Context.Animator.SetBool(Context.AnimatorAimingHash, true);

            Context.AimController.StartAiming();
        }

        public override void Update()
        {
            _stateMachine.Tick();
            HandleAnimation();
            RotateToAim();
            HandleShooting();
            HandleReloading();
        }

        public override void Exit()
        {
            Context.AimController.StopAiming();

            Context.Animator.SetBool(Context.AnimatorAimingHash, false);

            _stateMachine.SetState(EmptyState.Instance);
        }

        private void HandleAnimation()
        {
            // TODO: better way to find out movement speed

            // Set movement animations
            Context.Animator.SetFloat(Context.AnimatorVelocityXHash, Context.MovementRelativeDirection.x * 2.0f);
            Context.Animator.SetFloat(Context.AnimatorVelocityYHash, Context.MovementRelativeDirection.y * 2.0f);
        }

        private void RotateToAim()
        {
            Vector3 aimPositionAdjusted = new(Context.AimPositionProvider.Position.x, Context.Transform.position.y, Context.AimPositionProvider.Position.z);
            Vector3 aimDirection = (aimPositionAdjusted - Context.Transform.position).normalized;
            Context.Transform.forward = Vector3.Lerp(Context.Transform.forward, aimDirection, Context.AimRotationSpeed * Time.deltaTime);
        }

        private void HandleShooting()
        {
            if (Context.IsReloading)
                return;

            if (Context.IsShooting)
            {
                Context.WeaponController.PullTheTrigger();
            }
            else
            {
                Context.WeaponController.ReleaseTheTrigger();
            }
        }

        private void HandleReloading()
        {
            if (Context.IsShooting)
                return;

            if (Context.IsReloading)
            {
                Context.Animator.SetBool(Context.AnimatorReloadingHash, true);
            }
            else
            {
                Context.Animator.SetBool(Context.AnimatorReloadingHash, false);
            }
        }
    }
}