using UnityEngine;

namespace NPCSystem
{
    public interface IShotAlertZoneRaycaster
    {
        void RaycastShotAlertZones(Vector3 shotPosition,
                                   Vector3 shotDirection,
                                   float shotDistance);
    }
}