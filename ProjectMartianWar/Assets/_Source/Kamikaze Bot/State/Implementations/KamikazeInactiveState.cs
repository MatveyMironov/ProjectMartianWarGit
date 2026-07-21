using UnityEngine;

namespace NPCSystem
{
    public class KamikazeInactiveState : AKamikazeState
    {
        public KamikazeInactiveState(KamikazeBotMB context) : base(context)
        {
        }

        protected override Color GizmosColor => Color.white;

        public override void OnEnter()
        {
            //Debug.Log("Inactive");
        }

        public override void Exit()
        {
            
        }

        public override void Update()
        {

        }
    }
}