using HierarchicalStateMachine;
using System;

namespace PlayerController
{
    public abstract class APlayerState : IState
    {
        protected PlayerController_MB Context;

        protected APlayerState(PlayerController_MB context)
        {
            Context = context != null ? context : throw new ArgumentNullException(nameof(context));
        }

        public abstract void Enter();
        public abstract void Update();
        public abstract void Exit();
    }
}