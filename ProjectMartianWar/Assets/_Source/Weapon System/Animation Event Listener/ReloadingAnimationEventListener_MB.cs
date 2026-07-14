using PlayerController;
using UnityEngine;
using WeaponSystem.WeaponController;

namespace ReloadingAnimation
{
    public class ReloadingAnimationEventListener_MB : MonoBehaviour
    {
        [SerializeField] private WeaponController_MB weaponController;
        [SerializeField] private HumanoidBodyControllerMB humanoidBodyController;

        public void OnStartReload(AnimationEvent animationEvent)
        {
            weaponController.StartReload();
        }

        public void OnFinishReload(AnimationEvent animationEvent)
        {
            weaponController.FinishReload();
        }

        public void OnCharge(AnimationEvent animationEvent)
        {
            weaponController.Charge();
        }

        public void OnReloadingFinished(AnimationEvent animationEvent)
        {
            humanoidBodyController.IsReloadingFinished = true;
        }
    }
}