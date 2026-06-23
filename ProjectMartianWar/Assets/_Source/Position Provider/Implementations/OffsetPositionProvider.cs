using System;
using UnityEngine;

namespace PositionProvider.Implementations.Offset
{
    public class OffsetPositionProvider : IPositionProvider
    {
        private readonly IPositionProvider _positionProvider;
        private readonly Vector3 _offset;

        public OffsetPositionProvider(IPositionProvider positionProvider, Vector3 offset)
        {
            _positionProvider = positionProvider ?? throw new ArgumentNullException(nameof(positionProvider));
            _offset = offset;
        }

        public Vector3 Position => _positionProvider.Position + _offset;
        public event Action OnPositionUpdated
        {
            add => _positionProvider.OnPositionUpdated += value;
            remove => _positionProvider.OnPositionUpdated -= value;
        }
    }
}