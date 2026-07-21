using HierarchicalStateMachine;
using UnityEngine;

namespace NPCSystem
{
    public abstract class ABotState : IState
    {
        protected readonly ABotMB Context;

        protected ABotState(ABotMB context)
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