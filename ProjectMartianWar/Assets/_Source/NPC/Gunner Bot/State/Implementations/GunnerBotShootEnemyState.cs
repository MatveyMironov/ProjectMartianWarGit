using UnityEngine;
using UnityEngine.AI;

namespace NPCSystem
{
    public class GunnerBotShootEnemyState : AGunnerBotState
    {
        public GunnerBotShootEnemyState(GunnerBotMB context) : base(context)
        {
        }

        protected override Color GizmosColor => Color.red;

        private NavMeshAgent NavMeshAgent => Context.NavMeshAgent;

        public override void OnEnter()
        {
            //Debug.Log("Shoot Enemy");
            NavMeshAgent.isStopped = true;
        }

        public override void Update()
        {
            //TODO: use gun
            //Debug.Log("Shoot");
        }

        public override void Exit()
        {
            
        }
    }
}