using UnityEngine;
using WeaponSystem.WeaponMechanism.WeaponController;

namespace ReloadingAnimation
{
    public class ReloadingAnimationEventListener_MB : MonoBehaviour
    {
        [SerializeField] private WeaponController_MB weaponController;

        private void OnStartReload(AnimationEvent animationEvent)
        {
            weaponController.StartReload();
        }

        private void OnFinishReload(AnimationEvent animationEvent)
        {
            weaponController.FinishReload();
        }

        private void OnCharge(AnimationEvent animationEvent)
        {
            weaponController.Charge();
        }
    }
}