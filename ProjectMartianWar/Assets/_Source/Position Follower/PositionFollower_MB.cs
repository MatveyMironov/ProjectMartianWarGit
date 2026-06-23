using PositionProvider;
using UnityEngine;

namespace PositionFollower
{
    public class PositionFollower_MB : MonoBehaviour
    {
        [SerializeField] private APositionProviderMB positionProvider;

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