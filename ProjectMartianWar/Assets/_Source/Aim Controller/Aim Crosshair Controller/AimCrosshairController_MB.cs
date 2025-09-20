using UnityEngine;
using UnityEngine.UI;

namespace AimController
{
    public class AimCrosshairController_MB : AAimController_MB
    {
        [SerializeField] private Image crosshairImage;

        private AimCrosshairController _aimUIController;
        public AimCrosshairController AimUIController
        {
            get
            {
                _aimUIController ??= new(crosshairImage);

                return _aimUIController;
            }
        }

        public override void StartAiming() => AimUIController.StartAiming();
        public override void StopAiming() => AimUIController.StopAiming();
    }
}