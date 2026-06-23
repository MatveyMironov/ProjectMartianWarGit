using UnityEngine;

namespace WeaponSystem.Shot
{
    public interface IShot
    {
        void Shoot(Vector3 shotPosition, Vector3 shotDirection);
    }
}