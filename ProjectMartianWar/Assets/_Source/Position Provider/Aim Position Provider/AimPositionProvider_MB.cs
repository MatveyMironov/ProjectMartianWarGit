using PositionProvider;
using UnityEngine;

namespace AimPositionProvider
{
    public class AimPositionProvider_MB : APositionProvider_MB
    {
        [SerializeField] private LayerMask aimColliderLayerMask = new();

        private void Update()
        {
            Vector3 newAimPosition;
            Vector2 screenCenterPoint = new(Screen.width / 2.0f, Screen.height / 2.0f);
            Ray ray = Camera.main.ScreenPointToRay(screenCenterPoint);

            if (Physics.Raycast(ray, out RaycastHit hit, 999.0f, aimColliderLayerMask))
                newAimPosition = hit.point;
            else
                newAimPosition = ray.GetPoint(999.0f);

            if (Position != newAimPosition)
            {
                Position = newAimPosition;
                InvokePositionUpdatedEvent();
            }
        }
    }
}