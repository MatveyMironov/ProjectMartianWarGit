using UnityEngine;

namespace WeaponSystem.Shot.Implementations.Spawn
{
    public class SpawnShot : IShot
    {
        private readonly GameObject _spawnedObjectPrefab;

        public SpawnShot(GameObject spawnedObjectPrefab)
        {
            _spawnedObjectPrefab = spawnedObjectPrefab != null ? spawnedObjectPrefab : throw new System.ArgumentNullException(nameof(spawnedObjectPrefab));
        }

        public void Shoot(Vector3 shotPosition, Vector3 shotDirection)
        {
            Quaternion rotation = Quaternion.LookRotation(shotDirection);
            Object.Instantiate(_spawnedObjectPrefab, shotPosition, rotation);
        }
    }
}