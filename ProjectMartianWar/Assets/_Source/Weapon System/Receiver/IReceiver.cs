using UnityEngine;

namespace WeaponSystem.Receiver
{
    public interface IReceiver
    {
        public void FunctioningTick();
        public void PullTheTrigger();
        public void ReleaseTheTrigger();
        public void Charge();
    }
}
