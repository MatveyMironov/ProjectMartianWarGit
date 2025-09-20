namespace HierarchicalStateMachine
{
    public class EmptyState : IState
    {
        public readonly static EmptyState Instance = new();

        public void Enter()
        {
            
        }

        public void Exit()
        {
            
        }

        public void Update()
        {
            
        }
    }
}
