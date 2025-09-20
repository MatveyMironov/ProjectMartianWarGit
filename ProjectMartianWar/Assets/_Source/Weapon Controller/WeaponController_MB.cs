using AimPositionProvider;
using UnityEngine;

namespace Player.Shooting
{
    public class WeaponController_MB : MonoBehaviour
    {
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private Transform projectileSpawnPoint;

        [Space]
        [SerializeField] private AimPositionProvider_MB aimPositionProvider;

        private bool _hasShot;

        public void WeaponAction1()
        {
            if (_hasShot)
                return;
            _hasShot = true;

            Vector3 muzzlePosition = projectileSpawnPoint.position;
            Vector3 muzzleDirection = (aimPositionProvider.Position - muzzlePosition).normalized;
            Instantiate(projectilePrefab, muzzlePosition, Quaternion.LookRotation(muzzleDirection, Vector3.up));
        }

        public void WeaponAction2()
        {
            _hasShot = false;
        }
    }
}