using PositionProvider;
using UnityEngine;

namespace PositionFollower
{
    public class PositionFollower_MB : MonoBehaviour
    {
        [SerializeField] private APositionProvider_MB positionProvider;

        private void Start()
        {
            positionProvider.OnPositionUpdated += UpdateAimTargetPosition;
        }

        private void UpdateAimTargetPosition()
        {
            transform.position = positionProvider.Position;
        }
    }
}