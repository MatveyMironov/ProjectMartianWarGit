using System;

namespace AimController
{
    public class AimCombinedController : IAimController
    {
        private readonly IAimController[] _aimControllers;

        public AimCombinedController(IAimController[] aimControllers)
        {
            _aimControllers = aimControllers ?? throw new ArgumentNullException(nameof(aimControllers));
        }

        public void StartAiming()
        {
            foreach (var aimController in _aimControllers)
                aimController.StartAiming();
        }

        public void StopAiming()
        {
            foreach (var aimController in _aimControllers)
                aimController.StopAiming();
        }
    }
}
