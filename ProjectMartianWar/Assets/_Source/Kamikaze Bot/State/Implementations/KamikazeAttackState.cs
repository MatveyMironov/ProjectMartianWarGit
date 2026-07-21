using UnityEngine;
using UnityEngine.AI;

namespace NPCSystem
{
    public class KamikazeAttackState : AKamikazeState
    {
        protected override Color GizmosColor => Color.red;

        private NavMeshAgent NavMeshAgent => Context.NavMeshAgent;

        #region Enemy
        private bool PercievesEnemy => Context.PercievesEnemy;
        private bool KnowsEnemyPosition { get => Context.KnowsEnemyPosition; set => Context.KnowsEnemyPosition = value; }
        private Vector3 EnemyPosition => Context.EnemyPosition;
        #endregion

        private float AttackDistance => Context.AttackDistance;

        public KamikazeAttackState(KamikazeBotMB context) : base(context)
        {
        }

        public override void OnEnter()
        {

            NavMeshAgent.isStopped = false;
        }

        public override void Update()
        {
            UpdateDestination(EnemyPosition);
            AttackOrForgetEnemyPosition();

            void UpdateDestination(Vector3 newDestination)
            {
                if (NavMeshAgent.destination == newDestination) { return; }
                NavMeshAgent.destination = newDestination;
            }

            void AttackOrForgetEnemyPosition()
            {
                if (NavMeshAgent.remainingDistance > AttackDistance) { return; }
                if (!PercievesEnemy)
                {
                    KnowsEnemyPosition = false;
                    return;
                }

                Debug.Log("Attack");
            }
        }

        public override void Exit()
        {

        }
    }
}