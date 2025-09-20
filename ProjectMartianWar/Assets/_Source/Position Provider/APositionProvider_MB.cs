using System;
using UnityEngine;

namespace PositionProvider
{
    public class APositionProvider_MB : MonoBehaviour, IPositionProvider
    {
        public Vector3 Position { get; protected set; }

        public event Action OnPositionUpdated;

        protected void InvokePositionUpdatedEvent()
        {
            OnPositionUpdated?.Invoke();
        }
    }
}