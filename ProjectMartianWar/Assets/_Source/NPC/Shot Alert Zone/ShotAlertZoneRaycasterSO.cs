using UnityEngine;

namespace NPCSystem
{
    [CreateAssetMenu(fileName = "New Shot Alert Zone Raycaster", menuName = "Shot Laert Zone Raycaster")]
    public class ShotAlertZoneRaycasterSO : ScriptableObject, IShotAlertZoneRaycaster
    {
        [SerializeField] private LayerMask shotAlertZoneLayers;

        private IShotAlertZoneRaycaster _shotAlertZoneRaycaster;
        private IShotAlertZoneRaycaster ShotAlertZoneRaycaster  => _shotAlertZoneRaycaster ??= new ShotAlertZoneRaycaster(shotAlertZoneLayers);

        public void RaycastShotAlertZones(Vector3 shotPosition, Vector3 shotDirection, float shotDistance)
        {
            ShotAlertZoneRaycaster.RaycastShotAlertZones(shotPosition, shotDirection, shotDistance);
        }
    }
}