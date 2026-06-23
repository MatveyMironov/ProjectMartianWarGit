using System.Collections;
using UnityEngine;

namespace WeaponSystem
{
    public class TestRaycastWeaponEffectsController : IRaycastWeaponEffectsController
    {
        private readonly LineRenderer _lineRendererPrefab;
        private readonly float _lineRenderingTime;

        private readonly ICoroutineManager _coroutineManager;

        public TestRaycastWeaponEffectsController(LineRenderer lineRendererPrefab, float lineRenderingTime, ICoroutineManager coroutineManager)
        {
            _lineRendererPrefab = lineRendererPrefab != null ? lineRendererPrefab : throw new System.ArgumentNullException(nameof(lineRendererPrefab));
            _lineRenderingTime = lineRenderingTime;
            _coroutineManager = coroutineManager ?? throw new System.ArgumentNullException(nameof(coroutineManager));
        }

        public void CreateEffect(Vector3 shotPosition, Vector3 shotDirection, Vector3 hitPosition, Vector3 hitNormal)
        {
            _coroutineManager.StartCoroutine(RenderingShotLine(shotPosition, hitPosition));
        }

        private IEnumerator RenderingShotLine(Vector3 shotPosition, Vector3 hitPosition)
        {
            LineRenderer lineRenderer = Object.Instantiate(_lineRendererPrefab);
            lineRenderer.SetPosition(0, shotPosition);
            lineRenderer.SetPosition(1, hitPosition);

            yield return new WaitForSeconds(_lineRenderingTime);

            Object.Destroy(lineRenderer.gameObject);
        }
    }
}