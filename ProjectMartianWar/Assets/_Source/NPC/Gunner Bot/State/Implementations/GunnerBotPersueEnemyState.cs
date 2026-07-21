using UnityEngine;
using UnityEngine.AI;

namespace NPCSystem
{

    public class GunnerBotPersueEnemyState : AGunnerBotState
    {
        public GunnerBotPersueEnemyState(GunnerBotMB context) : base(context)
        {
        }

        protected override Color GizmosColor => Color.orangeRed;

        private NavMeshAgent NavMeshAgent => Context.NavMeshAgent;

        #region Enemy
        private bool PercievesEnemy => Context.PercievesEnemy;
        private bool KnowsEnemyPosition { get => Context.KnowsEnemyPosition; set => Context.KnowsEnemyPosition = value; }
        private Vector3 EnemyPosition => Context.EnemyPosition;
        #endregion

        public override void OnEnter()
        {
            //Debug.Log("Persue Enemy");
            NavMeshAgent.isStopped = false;
        }

        public override void Update()
        {
            UpdateDestination(EnemyPosition);
            LoseEnemy();

            void UpdateDestination(Vector3 newDestination)
            {
                if (NavMeshAgent.destination == newDestination) { return; }

                NavMeshAgent.destination = newDestination;
            }

            void LoseEnemy()
            {
                if (NavMeshAgent.remainingDistance > 1.0f) { return; }
                if (PercievesEnemy) { return; }

                KnowsEnemyPosition = false;
            }
        }

        public override void Exit()
        {

        }
    }
}