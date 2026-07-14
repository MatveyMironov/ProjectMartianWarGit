using AimController;
using HierarchicalStateMachine;
using PositionProvider;
using UnityEngine;

namespace PlayerController
{
    public class AimState : APlayerState
    {
        private readonly StateMachine _movementStateMachine;
        private readonly StateMachine _weaponStateMachine;

        public AimState(HumanoidBodyControllerMB context,
                              IdleState idleState,
                              WalkingState walkState,
                              PlayerReloadingState reloadingState,
                              ShootingState shootingState) : base(context)
        {
            _movementStateMachine = new();
            _movementStateMachine.AddAnyTransition(walkState, () => Context.MovementRelativeDirection != Vector2.zero);
            _movementStateMachine.AddAnyTransition(idleState, () => Context.MovementRelativeDirection == Vector2.zero);
            _movementStateMachine.SetState(EmptyState.Instance);

            _weaponStateMachine = new();
            _weaponStateMachine.AddAnyTransition(shootingState, () => Context.IsShooting && shootingState.CanShoot());
            _weaponStateMachine.AddTransition(shootingState, EmptyState.Instance, () => !Context.IsShooting);
            _weaponStateMachine.AddTransition(EmptyState.Instance, reloadingState, () => Context.IsReloading && reloadingState.CanReload());
            _weaponStateMachine.AddTransition(reloadingState, EmptyState.Instance, () => reloadingState.IsReloadingFinished);
            _weaponStateMachine.SetState(EmptyState.Instance);
        }

        private Animator Animator => Context.Animator;
        private float AimRigTargetWeight { get => Context.AimRigTargetWeight; set => Context.AimRigTargetWeight = value; }
        private AAimController_MB AimController => Context.AimController;
        private IPositionProvider AimPositionProvider => Context.AimPositionProvider;
        private Transform Transform => Context.Transform;
        private float AimRotationSpeed => Context.AimRotationSpeed;
        private int AnimatorAimingHash => Context.AnimatorAimingHash;

        public override void Enter()
        {
            //Debug.Log("Aim");
            Animator.SetBool(AnimatorAimingHash, true);
            AimRigTargetWeight = 1.0f;
            AimController.StartAiming();
        }

        public override void Update()
        {
            _movementStateMachine.Tick();
            _weaponStateMachine.Tick();
            RotateToAim();
        }

        public override void Exit()
        {
            _movementStateMachine.SetState(EmptyState.Instance);
            _weaponStateMachine.SetState(EmptyState.Instance);

            AimController.StopAiming();
            AimRigTargetWeight = 0.0f;
            Animator.SetBool(AnimatorAimingHash, false);
        }

        private void RotateToAim()
        {
            Vector3 transformPosition = Transform.position;
            float aimPositionX = AimPositionProvider.Position.x;
            float transformPositionY = transformPosition.y;
            float aimPositionZ = AimPositionProvider.Position.z;
            Vector3 aimPositionAdjusted = new(aimPositionX, transformPositionY, aimPositionZ);
            Vector3 aimDirection = (aimPositionAdjusted - transformPosition).normalized;

            float deltaRotation = AimRotationSpeed * Time.deltaTime;
            Transform.forward = Vector3.Lerp(Transform.forward, aimDirection, deltaRotation);
        }
    }
}