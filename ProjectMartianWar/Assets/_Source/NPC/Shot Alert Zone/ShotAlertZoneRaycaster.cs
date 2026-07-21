using UnityEngine;

namespace NPCSystem
{
    public class ShotAlertZoneRaycaster : IShotAlertZoneRaycaster
    {
        private readonly LayerMask _shotAlertZoneLayers;

        public ShotAlertZoneRaycaster(LayerMask shotAlertZoneLayers)
        {
            _shotAlertZoneLayers = shotAlertZoneLayers;
        }

        private readonly RaycastHit[] _raycastHits = new RaycastHit[10];

        public void RaycastShotAlertZones(Vector3 shotPosition,
                                          Vector3 shotDirection,
                                          float shotDistance)
        {
            Ray ray = new(shotPosition, shotDirection);
            Physics.RaycastNonAlloc(ray, _raycastHits, shotDistance, _shotAlertZoneLayers);

            foreach (var hit in _raycastHits)
            {
                if (hit.collider == null) { return; }
                if (!hit.collider.TryGetComponent(out ShotAlertZoneMB shotAlertZone)) { return; }

                shotAlertZone.Alert();
            }
        }
    }
}