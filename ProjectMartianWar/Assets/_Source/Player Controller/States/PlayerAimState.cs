using HierarchicalStateMachine;
using UnityEngine;

namespace PlayerController
{
    public class PlayerAimState : APlayerState
    {
        private readonly StateMachine _movementStateMachine;
        private readonly StateMachine _weaponStateMachine;

        public PlayerAimState(PlayerController_MB context,
                              PlayerIdleState idleState,
                              PlayerWalkState walkState,
                              PlayerReloadingState reloadingState,
                              PlayerShootingState shootingState) : base(context)
        {
            _movementStateMachine = new();
            _movementStateMachine.AddAnyTransition(walkState, () => Context.MovementRelativeDirection != Vector2.zero);
            _movementStateMachine.AddAnyTransition(idleState, () => Context.MovementRelativeDirection == Vector2.zero);
            _movementStateMachine.SetState(EmptyState.Instance);

            _weaponStateMachine = new();
            _weaponStateMachine.AddAnyTransition(shootingState, () => Context.IsShooting && shootingState.CanShoot());
            _weaponStateMachine.AddTransition(shootingState, EmptyState.Instance, () => !Context.IsShooting);
            _weaponStateMachine.AddTransition(EmptyState.Instance, reloadingState, () => Context.IsReloading && reloadingState.CanReload());
            _weaponStateMachine.AddTransition(reloadingState, EmptyState.Instance, () => reloadingState.IsReloadingFinished());
            _weaponStateMachine.SetState(EmptyState.Instance);
        }

        public override void Enter()
        {
            //Debug.Log("Aim");
            Context.Animator.SetBool(Context.AnimatorAimingHash, true);
            Context.AimRigTargetWeight = 1.0f;
            Context.AimController.StartAiming();
        }

        public override void Update()
        {
            _movementStateMachine.Tick();
            _weaponStateMachine.Tick();
            HandleAnimation();
            RotateToAim();
        }

        public override void Exit()
        {
            Context.AimController.StopAiming();
            Context.AimRigTargetWeight = 0.0f;
            Context.Animator.SetBool(Context.AnimatorAimingHash, false);

            _movementStateMachine.SetState(EmptyState.Instance);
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
    }
}