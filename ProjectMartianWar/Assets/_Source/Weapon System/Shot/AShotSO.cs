using UnityEngine;

namespace WeaponSystem.Shot
{
    //[CreateAssetMenu(fileName = "New Implementation Shot", menuName = "Weapon System/Shot/Implementation")]
    public abstract class AShotSO : ScriptableObject, IShot
    {
        private IShot _shot;
        private IShot Shot
        {
            get
            {
                return _shot ??= CreateShot();
            }
        }

        public void Shoot(Vector3 shotPosition, Vector3 shotDirection)
        {
            Shot.Shoot(shotPosition, shotDirection);
        }

        protected abstract IShot CreateShot();
    }
}