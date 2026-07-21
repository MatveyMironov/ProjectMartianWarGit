using UnityEngine;
using UnityEngine.AI;

namespace NPCSystem
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class KamikazeBotMB : ABotMB
    {
        #region Attack
        [Header("Attack")]
        [SerializeField] private float attackDistance;
        public float AttackDistance => attackDistance;
        #endregion

        protected override ABotState SetupActiveState()
        {
            return new KamikazeBotActiveState(this);
        }
    }
}