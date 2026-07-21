namespace NPCSystem
{
    public abstract class AKamikazeBotState : ABotState
    {
        protected new readonly KamikazeBotMB Context;
        protected AKamikazeBotState(KamikazeBotMB context) : base(context)
        {
            Context = context;
        }
    }
}