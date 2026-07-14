using HierarchicalStateMachine;
using UnityEngine;

namespace PlayerController
{
    public class FreeMovementState : APlayerState
    {
        private float _rotationVelocity;

        private readonly StateMachine _stateMachine;

        public FreeMovementState(HumanoidBodyControllerMB context,
                                       IdleState idleState,
                                       WalkingState walkState,
                                       SprintingState sprintState,
                                       PlayerJumpState jumpState) : base(context)
        {
            _stateMachine = new();
            _stateMachine.AddAnyTransition(idleState, () => Context.MovementRelativeDirection == Vector2.zero);
            _stateMachine.AddAnyTransition(walkState, () => Context.MovementRelativeDirection != Vector2.zero && !Context.IsSprinting);
            _stateMachine.AddAnyTransition(sprintState, () => Context.MovementRelativeDirection != Vector2.zero && Context.IsSprinting);
            _stateMachine.AddAnyTransition(jumpState, () => Context.IsJumping);
            _stateMachine.SetState(EmptyState.Instance);
        }

        private Vector2 MovementRelativeDirection => Context.MovementRelativeDirection;
        private Transform Transform => Context.Transform;
        private float TargetRotation => Context.TargetRotation;
        private float RotationSmoothTime => Context.RotationSmoothTime;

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
            if (MovementRelativeDirection != Vector2.zero)
            {
                // Rotate gradually to face the direction of the movement
                float rotation = Mathf.SmoothDampAngle(Transform.eulerAngles.y, TargetRotation, ref _rotationVelocity, RotationSmoothTime);
                Transform.rotation = Quaternion.Euler(0.0f, rotation, 0.0f);
            }
        }
    }
}