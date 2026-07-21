namespace NPCSystem
{
    public abstract class AGunnerBotState : ABotState
    {
        protected new readonly GunnerBotMB Context;

        protected AGunnerBotState(GunnerBotMB context) : base(context)
        {
            Context = context;
        }
    }
}