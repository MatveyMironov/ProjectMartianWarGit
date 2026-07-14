using UnityEngine;

namespace DirectionProviderSystem.Implementations
{
    public class TransformForwardDirectionProviderMB : ADirectionProviderMB
    {
        public override Vector3 GetDirection()
        {
            return transform.forward;
        }
    }
}