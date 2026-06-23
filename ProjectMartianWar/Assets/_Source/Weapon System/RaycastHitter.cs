using UnityEngine;

namespace WeaponSystem
{
    internal static class RaycastHitter
    {
        public static bool TryHit(
            Vector3 shotPosition,
            Vector3 shotDirection,
            float shotDistance,
            int hitableLayers,
            HitData hitData,
            out Vector3 hitPosition,
            out Vector3 hitNormal)
        {
            Ray ray = new(shotPosition, shotDirection);

            if (Physics.Raycast(ray, out RaycastHit hit, shotDistance, hitableLayers))
            {
                hitPosition = hit.point;
                hitNormal = hit.normal;

                if (hit.collider.TryGetComponent(out IHitable hitable))
                {
                    hitable.Hit(hitData);
                    return true;
                }

                return false;
            }

            hitPosition = ray.GetPoint(shotDistance);
            hitNormal = -shotDirection;
            return false;
        }
    }
}