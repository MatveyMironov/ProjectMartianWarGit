using HierarchicalStateMachine;
using UnityEngine;
using UnityEngine.AI;

namespace NPCSystem
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class KamikazeBotMB : MonoBehaviour
    {
        [Space]
        [SerializeField] private PatrolRouteMB patrolRoute;
        public IPatrolRoute PatrolRoute => patrolRoute;

        [Space]
        [SerializeField] private bool isActive;

        #region Sensor
        [Header("Sensor")]
        [SerializeField] private Transform sensorTransform;
        [SerializeField] private float sensorRadius;
        [SerializeField] private LayerMask sensedLayers;
        [SerializeField] private LayerMask obstructionLayers;
        public SphereVisualSensor Sensor { get; private set; }
        #endregion

        #region Attack
        [Header("Attack")]
        [SerializeField] private float attackDistance;
        public float AttackDistance => attackDistance;
        #endregion

        private NavMeshAgent _navMeshAgent;
        public NavMeshAgent NavMeshAgent => _navMeshAgent;

        private StateMachine _stateMachine;

        private Color _gizmosColor = Color.white;

        #region Enemy
        public bool PercievesEnemy { get; set; }
        public bool KnowsEnemyPosition { get; set; }
        public Vector3 EnemyPosition { get; set; }
        #endregion

        private void Awake()
        {
            _navMeshAgent = GetComponent<NavMeshAgent>();
        }

        private void Start()
        {
            CreateSensor();
            SetupStateMachine();

            #region Local Functions
            void SetupStateMachine()
            {
                _stateMachine = new();
                KamikazeActiveState activeState = new(this);
                KamikazeInactiveState inactiveState = new(this);
                _stateMachine.AddTransition(inactiveState, activeState, () => isActive);
                _stateMachine.AddTransition(activeState, inactiveState, () => !isActive);
                _stateMachine.SetState(inactiveState);
            }

            void CreateSensor()
            {
                Sensor = new(sensorTransform, sensorRadius, sensedLayers, obstructionLayers);
            }
            #endregion
        }

        private void Update()
        {
            _stateMachine.Tick();
        }

        public void SetGizmosColor(Color color)
        {
            _gizmosColor = color;
        }

#if UNITY_EDITOR
        [Header("State Gizmos")]
        [SerializeField] private Vector3 gizmosSphereOffset;
        [SerializeField] private float gizmosSphereRadius;

        [Header("Vision Gizmos")]
        [SerializeField] private Color percievedEnemyColor;
        [SerializeField] private Color knownEnemyColor;
        [SerializeField] private Vector3 cubeSize;
        private void OnDrawGizmos()
        {
            DrawStateGizmos();
            DrawEnemyPositionGizmos();

            void DrawEnemyPositionGizmos()
            {
                if (!KnowsEnemyPosition) { return; }

                if (PercievesEnemy)
                {
                    Gizmos.color = percievedEnemyColor;
                }
                else
                {
                    Gizmos.color = knownEnemyColor;
                }

                Gizmos.DrawCube(EnemyPosition, cubeSize);
            }

            void DrawStateGizmos()
            {
                Gizmos.color = _gizmosColor;
                Gizmos.DrawSphere(transform.position + gizmosSphereOffset, gizmosSphereRadius);
            }
        }
#endif
    }
}