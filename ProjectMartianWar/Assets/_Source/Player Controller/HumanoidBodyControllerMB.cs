using AimController;
using DirectionProviderSystem;
using HierarchicalStateMachine;
using PositionProvider.Implementations.Aim;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using WeaponSystem.WeaponController;

namespace PlayerController
{
    public class HumanoidBodyControllerMB : MonoBehaviour
    {
        #region Movement
        [Header("Movement")]
        [SerializeField] private ADirectionProviderMB lookDirectionProvider;
        [SerializeField] private float walkingSpeed;
        [SerializeField] private float sprintingSpeed;
        [SerializeField] private float speedChangeRate;
        [Tooltip("How fast the character turns to face movement direction")]
        [Range(0.0f, 0.3f)]
        [SerializeField] private float rotationSmoothTime;

        public ADirectionProviderMB LookDirectionProvider => lookDirectionProvider;
        public float WalkingSpeed { get => walkingSpeed; }
        public float SprintingSpeed { get => sprintingSpeed; }
        public float SpeedChangeRate { get => speedChangeRate; }
        public float RotationSmoothTime { get => rotationSmoothTime; }
        #endregion

        #region Jump
        [Header("Jump")]
        [Tooltip("The height the player can jump")]
        [SerializeField] private float jumpHeight = 1.2f;
        [Tooltip("Time required to pass before being able to jump again. Set to 0f to instantly jump again")]
        [SerializeField] private float jumpTimeout = 0.5f;

        public float JumpHeight { get => jumpHeight; }
        public float JumpTimeout { get => jumpTimeout; }
        #endregion

        #region Grounded
        [Header("Grounded")]
        [Tooltip("What layers the character uses as ground")]
        [SerializeField] private LayerMask groundLayers;
        [Tooltip("Useful for rough ground")]
        [SerializeField] private float groundedOffset = -0.14f;
        [Tooltip("The radius of the grounded check. Should match the radius of the CharacterController")]
        [SerializeField] private float groundedRadius = 0.28f;
        [Tooltip("Small downward velocity to generate collisions and move on enclined surfaces")]
        [SerializeField] private float groundedVerticalVelocity = -0.2f;

        public LayerMask GroundLayers { get => groundLayers; }
        public float GroundOffset { get => groundedOffset; }
        public float GroundedRadius { get => groundedRadius; }
        public float GroundedVerticalVelocity { get => groundedVerticalVelocity; }
        #endregion

        #region Free Fall
        [Header("Free Fall")]
        [Tooltip("Time required to pass before entering the fall state. Useful for walking down stairs")]
        [SerializeField] private float fallTimeout = 0.15f;
        [SerializeField] private float freeFallAcceleration = -15.0f;
        [SerializeField] private float freeFallTerminalVelocity = 53.0f;

        public float FallTimeout { get => fallTimeout; }
        public float FreeFallAcceleration { get => freeFallAcceleration; }
        public float FreeFallTerminalVelocity { get => freeFallTerminalVelocity; }

        private float _fallTimeoutDeltaTime;
        #endregion

        #region Aiming
        [Header("Aiming")]
        [SerializeField] private AAimController_MB aimController;
        [SerializeField] private AimPositionProviderMB aimPositionProvider;
        [SerializeField] private float aimRotationSpeed;

        public AAimController_MB AimController { get => aimController; }
        public AimPositionProviderMB AimPositionProvider { get => aimPositionProvider; }
        public float AimRotationSpeed { get => aimRotationSpeed; }

        [Header("Aiming Animation")]
        [SerializeField] private string animatorAimingName;

        public int AnimatorAimingHash { get; private set; }

        [Header("Aiming Rig")]
        [SerializeField] private Rig aimRig;
        [SerializeField] private float aimTransitionSpeed;

        public Rig AimRig { get => aimRig; }
        public float AimTransitionSpeed { get => aimTransitionSpeed; }

        [Header("Left Hand Grip Rig")]
        [SerializeField] private Rig leftHandGripRig;
        [SerializeField] private float leftHandGripTransitionSpeed;

        public Rig LeftHandGripRig { get => leftHandGripRig; }
        public float LeftHandGripRigTransitionSpeed { get => leftHandGripTransitionSpeed; }
        #endregion

        #region Reloading
        [Header("Reloading")]
        [SerializeField] private string animatorReloadingName;

        public int AnimatorReloadingHash { get; private set; }
        #endregion

        #region Shooting
        [Header("Shooting")]
        [SerializeField] private WeaponController_MB shootingController;

        public WeaponController_MB WeaponController { get => shootingController; }

        [Header("Shooting Animation")]
        [SerializeField] private string animatorShootName;

        public int AnimatorShootHash { get; private set; }
        #endregion

        #region Animation
        [Header("Animation")]
        [SerializeField] private Animator animator;
        [SerializeField] private string animatorSpeedName;
        [SerializeField] private string animatorGroundedName;
        [SerializeField] private string animatorJumpName;
        [SerializeField] private string animatorVelocityXName;
        [SerializeField] private string animatorVelocityYName;

        public Animator Animator { get => animator; }
        public int AnimatorSpeedHash { get; private set; }
        public int AnimatorGroundedHash { get; private set; }
        public int AnimatorJumpHash { get; private set; }
        public int AnimatorVelocityXHash { get; private set; }
        public int AnimatorVelocityYHash { get; private set; }
        #endregion

        #region References
        [Header("References")]
        [SerializeField] private CharacterController characterController;

        public Vector3 CharacterControllerVelocity { get => characterController.velocity; }
        public Transform Transform { get => transform; }
        #endregion

        public Vector2 MovementRelativeDirection { get; private set; }
        public bool IsSprinting { get; private set; }
        public bool IsAiming { get; private set; }
        public bool IsReloading { get; private set; }
        public bool IsShooting { get; private set; }
        public bool IsJumping { get; set; }

        public bool IsReloadingFinished { get; set; }

        public float TargetSpeed { get; set; }
        public float TargetRotation { get; set; }
        public float VerticalVelocity { get; set; }
        public Vector3 HorizontalVelocity { get; set; }
        public Vector3 AppliedVelocity { get { return new(HorizontalVelocity.x, VerticalVelocity, HorizontalVelocity.z); } }
        public float AimRigTargetWeight { get; set; }
        public bool IsLeftHandGripping { get; set; }


        private StateMachine _stateMachine;

        private void Start()
        {
            HashAnimations();
            ResetFallTimeout();
            SetupStateMachine();

            #region Local Functions
            void HashAnimations()
            {
                AnimatorSpeedHash = Animator.StringToHash(animatorSpeedName);
                AnimatorGroundedHash = Animator.StringToHash(animatorGroundedName);
                AnimatorJumpHash = Animator.StringToHash(animatorJumpName);
                AnimatorAimingHash = Animator.StringToHash(animatorAimingName);
                AnimatorVelocityXHash = Animator.StringToHash(animatorVelocityXName);
                AnimatorVelocityYHash = Animator.StringToHash(animatorVelocityYName);
                AnimatorShootHash = Animator.StringToHash(animatorShootName);
                AnimatorReloadingHash = Animator.StringToHash(animatorReloadingName);
            }

            void ResetFallTimeout()
            {
                _fallTimeoutDeltaTime = fallTimeout;
            }

            void SetupStateMachine()
            {
                IdleState idleState = new(this);
                WalkingState walkState = new(this);
                SprintingState sprintState = new(this);
                PlayerJumpState jumpState = new(this);
                FreeMovementState freeMovementState = new(this, idleState, walkState, sprintState, jumpState);

                ShootingState shootingState = new(this);
                PlayerReloadingState reloadingState = new(this);
                AimState aimState = new(this, idleState, walkState, reloadingState, shootingState);

                PlayerGroundedState groundedState = new(this, freeMovementState, aimState);

                FallState fallState = new(this);

                _stateMachine = new();
                _stateMachine.AddTransition(groundedState, fallState, () => !CheckIfGrounded());
                _stateMachine.AddTransition(fallState, groundedState, () => CheckIfGrounded());
                _stateMachine.SetState(groundedState);
            }
            #endregion
        }

        private void Update()
        {
            TickStateMachine();
            MoveWithAppliedVelocity();

            #region Local Functions
            void TickStateMachine()
            {
                _stateMachine.Tick();
            }

            void MoveWithAppliedVelocity()
            {
                characterController.Move(AppliedVelocity * Time.deltaTime);
            }
            #endregion
        }

        #region Controls
        public void Move(Vector2 direction)
        {
            MovementRelativeDirection = direction.normalized;
        }

        public void Sprint(bool isSprinting)
        {
            IsSprinting = isSprinting;
        }

        public void Jump(bool isJumping)
        {
            IsJumping = isJumping;
        }

        public void Aim(bool isAiming)
        {
            IsAiming = isAiming;
        }

        public void Shoot(bool isShooting)
        {
            IsShooting = isShooting;
        }

        public void Reload(bool isReloading)
        {
            IsReloading = isReloading;
        }
        #endregion

        private bool CheckIfGrounded()
        {
            if (VerticalVelocity > 0.0f)
            {
                _fallTimeoutDeltaTime = 0.0f;
                return false;
            }

            Vector3 spherePosition = new(transform.position.x, transform.position.y - groundedOffset, transform.position.z);
            if (Physics.CheckSphere(spherePosition, groundedRadius, groundLayers, QueryTriggerInteraction.Ignore))
            {
                _fallTimeoutDeltaTime = fallTimeout;
                return true;
            }

            if (_fallTimeoutDeltaTime > 0.0f)
            {
                _fallTimeoutDeltaTime -= Time.deltaTime;
            }

            return true;
        }
    }
}