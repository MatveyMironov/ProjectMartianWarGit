using UnityEngine;

namespace WeaponSystem
{
    public class MultipleMuzzlesShooterBodyMB : MonoBehaviour
    {
        [SerializeField] private Transform[] muzzles = new Transform[0];

        public Transform[] Muzzles => muzzles;
    }
}