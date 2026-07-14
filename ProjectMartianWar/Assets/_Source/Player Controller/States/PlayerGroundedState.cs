using DirectionProviderSystem;
using HierarchicalStateMachine;
using PlayerController;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class PlayerGroundedState : APlayerState
{
    private readonly StateMachine _stateMachine;

    public PlayerGroundedState(HumanoidBodyControllerMB context,
                               FreeMovementState freeMovementState,
                               AimState aimState) : base(context)
    {
        _stateMachine = new();
        _stateMachine.AddAnyTransition(aimState, () => Context.IsAiming);
        _stateMachine.AddAnyTransition(freeMovementState, () => !Context.IsAiming);
        _stateMachine.SetState(EmptyState.Instance);
    }

    private float _speed;
    private Vector2 _direction;

    private float VerticalVelocity { get => Context.VerticalVelocity; set => Context.VerticalVelocity = value; }
    private float GroundedVerticalVelocity => Context.GroundedVerticalVelocity;

    private Animator Animator => Context.Animator;
    private int AnimatorGroundedHash => Context.AnimatorGroundedHash;
    private int AnimatorSpeedHash => Context.AnimatorSpeedHash;
    private int AnimatorVelocityXHash => Context.AnimatorVelocityXHash;
    private int AnimatorVelocityYHash => Context.AnimatorVelocityYHash;


    private bool IsLeftHandGripping => Context.IsLeftHandGripping;
    private Rig LeftHandGripRig => Context.LeftHandGripRig;
    private float LeftGripTransitionSpeed => Context.LeftHandGripRigTransitionSpeed;

    private float WalkingSpeed => Context.WalkingSpeed;
    private float SpeedChangeRate => Context.SpeedChangeRate;

    private Rig AimRig => Context.AimRig;
    private float AimTransitionSpeed => Context.AimTransitionSpeed;
    private float AimRigTargetWeight => Context.AimRigTargetWeight;

    private Vector2 MovementRelativeDirection => Context.MovementRelativeDirection;
    private IDirectionProvider LookDirectionProvider => Context.LookDirectionProvider;
    private float TargetAngleY { get => Context.TargetRotation; set => Context.TargetRotation = value; }

    public override void Enter()
    {
        //Debug.Log("Grounded");
        VerticalVelocity = GroundedVerticalVelocity;
        Animator.SetBool(AnimatorGroundedHash, true);
    }

    public override void Update()
    {
        CalculateAndSetTargetAngleY();
        _stateMachine.Tick();
        HandleMovement();
        HandleAnimation();
        HandleAimRigging();
        HandleLeftHandGripRigging();

        #region Local Functions
        void CalculateAndSetTargetAngleY()
        {
            if (MovementRelativeDirection == Vector2.zero)
            { return; }

            float relativeAngleY = Mathf.Atan2(MovementRelativeDirection.x, MovementRelativeDirection.y) * Mathf.Rad2Deg;
            Vector3 lookDirection = LookDirectionProvider.GetDirection();
            Quaternion lookRotation = Quaternion.LookRotation(lookDirection);
            TargetAngleY = relativeAngleY + lookRotation.eulerAngles.y;
        }

        void HandleMovement()
        {
            float currentSpeed = new Vector3(Context.CharacterControllerVelocity.x, 0.0f, Context.CharacterControllerVelocity.z).magnitude;
            _speed = Mathf.Lerp(currentSpeed, Context.TargetSpeed, Time.deltaTime * Context.SpeedChangeRate);
            //if (_speed <= 0.01f)
            //{
            //    _speed = 0.0f;
            //}

            Vector3 targetDirection = Quaternion.Euler(0.0f, TargetAngleY, 0.0f) * Vector3.forward;
            Context.HorizontalVelocity = targetDirection.normalized * _speed;
        }

        void HandleAnimation()
        {
            if (MovementRelativeDirection != Vector2.zero)
            {
                _direction = Vector2.Lerp(_direction, MovementRelativeDirection, SpeedChangeRate * Time.deltaTime);
            }

            Animator.SetFloat(AnimatorSpeedHash, _speed);
            Animator.SetFloat(AnimatorVelocityXHash, _direction.x * _speed / WalkingSpeed);
            Animator.SetFloat(AnimatorVelocityYHash, _direction.y * _speed / WalkingSpeed);
        }

        void HandleAimRigging()
        {
            AimRig.weight = Mathf.Lerp(AimRig.weight, AimRigTargetWeight, AimTransitionSpeed * Time.deltaTime);
        }

        void HandleLeftHandGripRigging()
        {
            if (IsLeftHandGripping)
            {
                LeftHandGripRig.weight = Mathf.Lerp(LeftHandGripRig.weight, 1.0f, LeftGripTransitionSpeed * Time.deltaTime);
                return;
            }

            LeftHandGripRig.weight = 0.0f;
        }
        #endregion
    }

    public override void Exit()
    {
        Animator.SetBool(AnimatorGroundedHash, false);
        _stateMachine.SetState(EmptyState.Instance);
    }
}
