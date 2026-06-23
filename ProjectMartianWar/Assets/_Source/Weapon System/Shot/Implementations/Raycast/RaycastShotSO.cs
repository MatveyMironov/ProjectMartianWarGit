using UnityEngine;

namespace WeaponSystem.Shot.Implementations.Raycast
{
    [CreateAssetMenu(fileName = "New Raycast Shot", menuName = "Weapon System/Shot/Raycast")]
    public class RaycastShotSO : AShotSO
    {
        [SerializeField] private float maxDistance;
        [SerializeField] private LayerMask hitableLayers;

        [SerializeField] private LineRenderer lineRendererPrefab;
        [SerializeField] private float lineRenderingTime;

        [SerializeField] private int damagePoints;

        protected override IShot CreateShot()
        {
            ICoroutineManager coroutineManager = CoroutineManagerSingleton.Instance;
            TestRaycastWeaponEffectsController effectsController = new(lineRendererPrefab, lineRenderingTime, coroutineManager);
            return new RaycastShot(
                maxDistance,
                hitableLayers,
                effectsController,
                damagePoints);
        }
    }
}