using UnityEngine;

namespace AimController
{
    public abstract class AAimController_MB : MonoBehaviour, IAimController
    {
        public abstract void StartAiming();
        public abstract void StopAiming();
    }
}