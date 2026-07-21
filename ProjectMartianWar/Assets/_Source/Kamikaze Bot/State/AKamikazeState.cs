using HierarchicalStateMachine;
using UnityEngine;

namespace NPCSystem
{
    public abstract class AKamikazeState : IState
    {
        protected readonly KamikazeBotMB Context;

        protected AKamikazeState(KamikazeBotMB context)
        {
            Context = context;
        }

        protected abstract Color GizmosColor { get; }

        public void Enter()
        {
            Context.SetGizmosColor(GizmosColor);
            OnEnter();
        }

        public abstract void OnEnter();
        public abstract void Exit();
        public abstract void Update();
    }
}