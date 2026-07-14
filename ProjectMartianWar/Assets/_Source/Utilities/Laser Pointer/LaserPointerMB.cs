using UnityEngine;

namespace LaserPointer
{
    public class LaserPointerMB : MonoBehaviour
    {
        [SerializeField] private LineRenderer lineRenderer;
        [SerializeField] private float laserMaxDistance;

        private void Update()
        {
            Vector3 laserStartPoint = transform.position;
            Vector3 laserDirection = transform.forward;
            Vector3 laserEndPoint = GetLaserEndPoint(laserStartPoint, laserDirection, laserMaxDistance);
            DrawLaserLine(laserStartPoint, laserEndPoint);

            Vector3 GetLaserEndPoint(Vector3 laserStartPoint, Vector3 laserDirection, float laserMaxDistance)
            {
                Ray laserRay = new(laserStartPoint, laserDirection);
                if (Physics.Raycast(laserRay, out RaycastHit hit, laserMaxDistance))
                {
                    return hit.point;
                }

                return laserRay.GetPoint(laserMaxDistance);
            }

            void DrawLaserLine(Vector3 laserStartPoint, Vector3 laserEndPoint)
            {
                lineRenderer.SetPosition(0, laserStartPoint);
                lineRenderer.SetPosition(1, laserEndPoint);
            }
        }
    }
}