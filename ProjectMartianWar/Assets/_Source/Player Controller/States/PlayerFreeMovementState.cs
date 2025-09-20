using HierarchicalStateMachine;
using UnityEngine;

namespace PlayerController
{
    public class PlayerFreeMovementState : APlayerState
    {
        private float _rotationVelocity;

        private readonly StateMachine _stateMachine;

        public PlayerFreeMovementState(PlayerController_MB context,
                                       PlayerIdleState idleState,
                                       PlayerWalkState walkState,
                                       PlayerSprintState sprintState,
                                       PlayerJumpState jumpState) : base(context)
        {
            _stateMachine = new();
            _stateMachine.AddAnyTransition(idleState, () => Context.MovementRelativeDirection == Vector2.zero);
            _stateMachine.AddAnyTransition(walkState, () => Context.MovementRelativeDirection != Vector2.zero && !Context.IsSprinting);
            _stateMachine.AddAnyTransition(sprintState, () => Context.MovementRelativeDirection != Vector2.zero && Context.IsSprinting);
            _stateMachine.AddAnyTransition(jumpState, () => Context.IsJumping);
            _stateMachine.SetState(EmptyState.Instance);
        }

        public override void Enter()
        {
            //Debug.Log("Free Movement");
        }

        public override void Update()
        {
            _stateMachine.Tick();
            HandleMovement();
        }

        public override void Exit()
        {
            _stateMachine.SetState(EmptyState.Instance);
        }

        private void HandleMovement()
        {
            if (Context.MovementRelativeDirection != Vector2.zero)
            {
                // Rotate gradually to face the direction of the movement
                float rotation = Mathf.SmoothDampAngle(Context.Transform.eulerAngles.y, Context.TargetRotation, ref _rotationVelocity, Context.RotationSmoothTime);
                Context.Transform.rotation = Quaternion.Euler(0.0f, rotation, 0.0f);
            }
        }
    }
}