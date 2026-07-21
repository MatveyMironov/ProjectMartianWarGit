using UnityEngine;
using UnityEngine.AI;

namespace NPCSystem
{
    public class KamikazePatrolState : AKamikazeState
    {
        private const float targetRemainingDistance = 1.0f;

        public KamikazePatrolState(KamikazeBotMB context) : base(context)
        {
        }

        private int currentWaypointIndex;

        protected override Color GizmosColor => Color.blue;

        private IPatrolRoute PatrolRoute => Context.PatrolRoute;
        private NavMeshAgent NavMeshAgent => Context.NavMeshAgent;

        public override void OnEnter()
        {
            //Debug.Log("Patrol");
            if (!HasPatrolRoute()) { return; }
            SetNavMeshAgentDestinationToCurrentyWaypoint();
            NavMeshAgent.isStopped = false;
        }

        public override void Update()
        {
            if (NavMeshAgent.remainingDistance <= targetRemainingDistance)
            {
                currentWaypointIndex++;
                if (currentWaypointIndex >= PatrolRoute.Waypoints.Count)
                {
                    currentWaypointIndex = 0;
                }

                SetNavMeshAgentDestinationToCurrentyWaypoint();
            }
        }

        private void SetNavMeshAgentDestinationToCurrentyWaypoint()
        {
            Vector3 currentWaypoint = PatrolRoute.Waypoints[currentWaypointIndex];
            NavMeshAgent.destination = currentWaypoint;
        }

        public override void Exit()
        {
            NavMeshAgent.isStopped = true;
        }

        public bool HasPatrolRoute()
        {
            return PatrolRoute.Waypoints.Count > 0;
        }
    }
}