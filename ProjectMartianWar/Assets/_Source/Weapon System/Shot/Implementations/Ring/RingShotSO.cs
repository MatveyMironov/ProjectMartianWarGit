using UnityEngine;

namespace WeaponSystem.Shot.Implementations.Ring
{
    [CreateAssetMenu(fileName = "New Ring Shot", menuName = "Weapon System/Shot/Ring")]
    public class RingShotSO : AShotSO
    {
        [SerializeField] private AShotSO[] shots;
        [SerializeField] private float sectorRotationAngleOffset;
        [SerializeField] private float sectorShotPositionOffset;
        [SerializeField] private float scatterAngle;

        protected override IShot CreateShot()
        {
            return new RingShot(
                shots,
                sectorRotationAngleOffset,
                sectorShotPositionOffset,
                scatterAngle);
        }
    }
}