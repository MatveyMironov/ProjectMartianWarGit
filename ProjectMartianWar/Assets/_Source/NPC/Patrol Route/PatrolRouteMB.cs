using System.Collections.Generic;
using UnityEngine;

namespace NPCSystem
{
    public class PatrolRouteMB : MonoBehaviour, IPatrolRoute
    {
        private readonly List<Vector3> _waypoints = new();
        public List<Vector3> Waypoints => _waypoints;

        private void Awake()
        {
            int childCount = transform.childCount;
            for (int i = 0; i < childCount; i++)
            {
                Transform child = transform.GetChild(i);
                _waypoints.Add(child.position);
            }
        }
    }
}