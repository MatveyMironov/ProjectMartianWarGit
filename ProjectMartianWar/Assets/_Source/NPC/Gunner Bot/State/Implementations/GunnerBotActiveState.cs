using HierarchicalStateMachine;
using UnityEngine;

namespace NPCSystem
{
    public class GunnerBotActiveState : AGunnerBotState
    {
        private readonly StateMachine _stateMachine;
        private readonly ABotState _initialState;

        public GunnerBotActiveState(GunnerBotMB context) : base(context)
        {
            _stateMachine = new();
            BotIdleState idleState = new(context);
            BotPatrolState patrolState = new(context);
            GunnerBotCombatState combatState = new(context);
            _stateMachine.AddTransition(idleState, patrolState, () => patrolState.HasPatrolRoute());
            _stateMachine.AddAnyTransition(combatState, () => KnowsEnemyPosition);
            _stateMachine.AddTransition(combatState, idleState, () => !KnowsEnemyPosition);

            _initialState = idleState;
        }

        protected override Color GizmosColor => Color.green;

        private SphereVisualSensor Sensor => Context.Sensor;

        #region Enemy
        private bool PercievesEnemy { get => Context.PercievesEnemy; set => Context.PercievesEnemy = value; }
        private bool KnowsEnemyPosition { get => Context.KnowsEnemyPosition; set => Context.KnowsEnemyPosition = value; }
        private Vector3 EnemyPosition { get => Context.EnemyPosition; set => Context.EnemyPosition = value; }
        #endregion

        public override void OnEnter()
        {
            //Debug.Log("Active");
            _stateMachine.SetState(_initialState);
        }

        public override void Update()
        {
            Sense();
            TickStateMachine();

            void TickStateMachine()
            {
                _stateMachine.Tick();
            }

            void Sense()
            {
                PercievesEnemy = false;

                Collider[] sensedColliders = Sensor.Sense();

                foreach (Collider collider in sensedColliders)
                {
                    SensePlayer(collider);
                }
            }

            void SensePlayer(Collider collider)
            {
                if (collider.TryGetComponent(out PlayerVisibalPartMB playerVisibility))
                {
                    PercievesEnemy = true;
                    EnemyPosition = playerVisibility.GetPlayerPosition();
                    KnowsEnemyPosition = true;
                }
            }
        }

        public override void Exit()
        {
            
        }
    }
}