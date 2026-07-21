using UnityEngine;
using UnityEngine.AI;

namespace NPCSystem
{
    public class GunnerBotTakeCoverState : AGunnerBotState
    {
        public GunnerBotTakeCoverState(GunnerBotMB context) : base(context)
        {
        }

        protected override Color GizmosColor => Color.orange;

        private float _takeCoverTimer;

        private NavMeshAgent NavMeshAgent => Context.NavMeshAgent;

        public override void OnEnter()
        {
            Debug.Log("Take Cover");
            NavMeshAgent.isStopped = false;
            _takeCoverTimer = 0.0f;
        }

        public override void Update()
        {
            //TODO: take cover
            Debug.Log("Take Cover");
            TickTakeCoverTimer();

            void TickTakeCoverTimer()
            {
                _takeCoverTimer += Time.deltaTime;
            }
        }

        public override void Exit()
        {
            
        }
    }
}