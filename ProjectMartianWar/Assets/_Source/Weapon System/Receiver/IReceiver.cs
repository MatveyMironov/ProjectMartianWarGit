using UnityEngine;

namespace WeaponSystem.Receiver
{
    public interface IReceiver
    {
        public void FunctioningTick(Vector3 muzzlePosition, Quaternion muzzleRotation);
        public void PullTheTrigger();
        public void ReleaseTheTrigger();
        public void Charge();
    }
}
