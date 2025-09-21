using HierarchicalStateMachine;
using PlayerController;
using UnityEngine;

public class PlayerGroundedState : APlayerState
{
    private float _speed;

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
        HandleAimRig();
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

        // Set movement animations
        Context.Animator.SetFloat(Context.AnimatorSpeedHash, _speed);
    }

    private void HandleAimRig()
    {
        Context.AimRig.weight = Mathf.MoveTowards(Context.AimRig.weight, Context.AimRigTargetWeight, Context.AimTransitionSpeed * Time.deltaTime);
    }
}
