using UnityEngine;

namespace WeaponSystem.Shot.Implementations.Spawn
{
    [CreateAssetMenu(fileName = "New Spawn Shot", menuName = "Weapon System/Shot/Spawn")]
    public class SpawnShotSO : AShotSO
    {
        [SerializeField] private GameObject spawnedObjectPrefab;

        protected override IShot CreateShot()
        {
            return new SpawnShot(spawnedObjectPrefab);
        }
    }
}