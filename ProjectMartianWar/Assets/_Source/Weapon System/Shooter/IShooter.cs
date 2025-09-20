using UnityEngine;

namespace WeaponSystem.Shooter
{
    public interface IShooter
    {
        public void Shoot(Vector3 muzzlePosition, Quaternion muzzleRotation);
    }
}
