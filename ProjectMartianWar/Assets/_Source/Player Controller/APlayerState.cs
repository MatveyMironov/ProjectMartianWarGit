using HierarchicalStateMachine;
using System;

namespace PlayerController
{
    public abstract class APlayerState : IState
    {
        protected HumanoidBodyControllerMB Context;

        protected APlayerState(HumanoidBodyControllerMB context)
        {
            Context = context != null ? context : throw new ArgumentNullException(nameof(context));
        }

        public abstract void Enter();
        public abstract void Update();
        public abstract void Exit();
    }
}