using UnityEngine;

namespace DirectionProviderSystem
{
    public interface IDirectionProvider
    {
        Vector3 GetDirection();
    }
}