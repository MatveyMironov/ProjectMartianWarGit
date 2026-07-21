using UnityEngine;

namespace NPCSystem
{
    public class BotIdleState : ABotState
    {
        public BotIdleState(ABotMB context) : base(context)
        {
        }

        protected override Color GizmosColor => Color.green;

        public override void OnEnter()
        {
            //Debug.Log("Idle");
        }

        public override void Update()
        {
            
        }

        public override void Exit()
        {
        }
    }
}