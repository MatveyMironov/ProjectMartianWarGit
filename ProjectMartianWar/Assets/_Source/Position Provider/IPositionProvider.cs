using System;
using UnityEngine;

namespace PositionProvider
{
    public interface IPositionProvider
    {
        public Vector3 Position { get; }

        public event Action OnPositionUpdated;
    }
}