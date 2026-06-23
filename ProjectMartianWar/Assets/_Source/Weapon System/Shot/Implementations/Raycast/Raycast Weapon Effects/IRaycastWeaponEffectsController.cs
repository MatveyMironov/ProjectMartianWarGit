using UnityEngine;

namespace WeaponSystem
{
    public interface IRaycastWeaponEffectsController
    {
        void CreateEffect(Vector3 shotPosition, Vector3 shotDirection, Vector3 hitPosition, Vector3 hitNormal);
    }
}