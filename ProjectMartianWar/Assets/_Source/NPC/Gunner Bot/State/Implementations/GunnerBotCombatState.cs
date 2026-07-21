using HierarchicalStateMachine;
using UnityEngine;
using UnityEngine.AI;

namespace NPCSystem
{

    public class GunnerBotCombatState : AGunnerBotState
    {
        private readonly StateMachine _stateMachine;
        private readonly AGunnerBotState _initialState;

        public GunnerBotCombatState(GunnerBotMB context) : base(context)
        {
            _stateMachine = new();
            GunnerBotPersueEnemyState persueEnemyState = new(context);
            GunnerBotShootEnemyState shootEnemyState = new(context);
            GunnerBotTakeCoverState takeCoverState = new(context);
            _stateMachine.AddTransition(persueEnemyState, shootEnemyState, () => PercievesEnemy);
            _stateMachine.AddTransition(shootEnemyState, persueEnemyState, () => !PercievesEnemy);
            _stateMachine.AddAnyTransition(takeCoverState, () => IsShotAt);
            _stateMachine.AddTransition(takeCoverState, persueEnemyState, () => !IsShotAt);
            _initialState = persueEnemyState;
        }

        protected override Color GizmosColor => Color.red;

        private bool PercievesEnemy => Context.PercievesEnemy;
        private bool IsShotAt => Context.IsShotAt;

        public override void OnEnter()
        {
            Debug.Log("Combat");
            _stateMachine.SetState(_initialState);
        }

        public override void Update()
        {
            _stateMachine.Tick();
        }

        public override void Exit()
        {
            
        }
    }
}