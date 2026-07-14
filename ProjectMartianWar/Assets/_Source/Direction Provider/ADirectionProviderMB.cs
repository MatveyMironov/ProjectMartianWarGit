using UnityEngine;

namespace DirectionProviderSystem
{
    public abstract class ADirectionProviderMB : MonoBehaviour, IDirectionProvider
    {
        public abstract Vector3 GetDirection();
    }
}