using System;
using UnityEngine.UI;

namespace AimController
{
    public class AimCrosshairController : IAimController
    {
        private readonly Image _crosshairImage;

        public AimCrosshairController(Image crosshairImage)
        {
            _crosshairImage = crosshairImage != null ? crosshairImage : throw new ArgumentNullException(nameof(crosshairImage));
        }

        public void StartAiming()
        {
            _crosshairImage.enabled = true;
        }

        public void StopAiming()
        {
            _crosshairImage.enabled = false;
        }
    }
}