using HierarchicalStateMachine;
using PlayerController;
using UnityEngine;

public class PlayerGroundedState : APlayerState
{
    private readonly StateMachine _stateMachine;

    public PlayerGroundedState(PlayerController_MB context,
                               PlayerFreeMovementState freeMovementState,
                               PlayerAimState aimState) : base(context)
    {
        _stateMachine = new();
        _stateMachine.AddAnyTransition(aimState, () => Context.IsAiming);
        _stateMachine.AddAnyTransition(freeMovementState, () => !Context.IsAiming);
        _stateMachine.SetState(EmptyState.Instance);
    }

    private float _speed;
    private Vector2 _direction;

    public override void Enter()
    {
        //Debug.Log("Grounded");

        Context.VerticalVelocity = Context.GroundedVerticalVelocity;

        Context.Animator.SetBool(Context.AnimatorGroundedHash, true);
    }

    public override void Update()
    {
        CalculateTargetRotation();
        _stateMachine.Tick();
        HandleMovement();
        HandleAnimation();
        HandleAimRig();
        HandleLeftHandGripRigging();
    }

    public override void Exit()
    {
        Context.Animator.SetBool(Context.AnimatorGroundedHash, false);

        _stateMachine.SetState(EmptyState.Instance);
    }

    private void CalculateTargetRotation()
    {
        if (Context.MovementRelativeDirection != Vector2.zero)
        {
            // Calculate angle of movement direction relative to player's camera
            Context.TargetRotation = Mathf.Atan2(Context.MovementRelativeDirection.x, Context.MovementRelativeDirection.y) * Mathf.Rad2Deg + Context.MainCamera.transform.eulerAngles.y;
        }
    }

    private void HandleMovement()
    {
        // Change speed gradually to achieve target speed
        float currentSpeed = new Vector3(Context.CharacterControllerVelocity.x, 0.0f, Context.CharacterControllerVelocity.z).magnitude;
        _speed = Mathf.Lerp(currentSpeed, Context.TargetSpeed, Time.deltaTime * Context.SpeedChangeRate);
        if (_speed <= 0.01f) _speed = 0.0f;

        // Calculate and apply velocity to player character
        Vector3 targetDirection = Quaternion.Euler(0.0f, Context.TargetRotation, 0.0f) * Vector3.forward;
        Context.HorizontalVelocity = targetDirection.normalized * _speed;
    }

    private void HandleAnimation()
    {
        if (Context.MovementRelativeDirection != Vector2.zero)
        {
            _direction = Vector2.Lerp(_direction, Context.MovementRelativeDirection, Context.SpeedChangeRate * Time.deltaTime);
        }

        Context.Animator.SetFloat(Context.AnimatorSpeedHash, _speed);
        Context.Animator.SetFloat(Context.AnimatorVelocityXHash, _direction.x * _speed / Context.WalkingSpeed);
        Context.Animator.SetFloat(Context.AnimatorVelocityYHash, _direction.y * _speed / Context.WalkingSpeed);
    }

    private void HandleAimRig()
    {
        Context.AimRig.weight = Mathf.Lerp(Context.AimRig.weight, Context.AimRigTargetWeight, Context.AimTransitionSpeed * Time.deltaTime);
        if (Context.AimRig.weight < 0.01f)
            Context.AimRig.weight = 0.0f;
    }

    private void HandleLeftHandGripRigging()
    {
        if (Context.IsLeftHandGripping)
        {
            Context.LeftHandGripRig.weight = Mathf.Lerp(Context.LeftHandGripRig.weight, 1.0f, Context.LeftHandRigTransitionSpeed * Time.deltaTime);
            if (Context.LeftHandGripRig.weight < 0.01f)
                Context.LeftHandGripRig.weight = 0.0f;
        }
        else
        {
            Context.LeftHandGripRig.weight = 0.0f;
        }
    }
}
