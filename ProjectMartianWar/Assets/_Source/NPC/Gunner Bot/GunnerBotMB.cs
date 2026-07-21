using UnityEngine;
using UnityEngine.AI;

namespace NPCSystem
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class GunnerBotMB : ABotMB
    {
        [SerializeField] private float takeCoverDelay;
        public float TakeCoverDelay => takeCoverDelay;

        public bool IsShotAt { get; set; }

        protected override ABotState SetupActiveState()
        {
            return new GunnerBotActiveState(this);
        }
    }
}